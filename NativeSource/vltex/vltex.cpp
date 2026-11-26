// Desktop GPUs have no ASTC. Decodes ASTC with astcenc and re-encodes to BC7 (bc7enc), or to raw RGBA.
#include <atomic>
#include <cstdint>
#include <cstring>
#include <map>
#include <mutex>
#include <thread>
#include <tuple>
#include <vector>
#include "astcenc.h"
#include "bc7enc.h"

#if defined(_WIN32)
#define VLTEX_API extern "C" __declspec(dllexport)
#else
#define VLTEX_API extern "C" __attribute__((visibility("default")))
#endif

namespace {

enum OutFormat { OUT_RGBA8 = 0, OUT_BC7 = 1, OUT_RGBA16F = 2 };

std::mutex gLock;
std::map<std::tuple<int, int, int>, astcenc_context*> gContexts;
bool gBc7Ready = false;

astcenc_context* GetContext(int bx, int by, int profile, unsigned threads) {
    auto key = std::make_tuple(bx, by, profile);
    auto it = gContexts.find(key);
    if (it != gContexts.end()) return it->second;
    astcenc_config config;
    if (astcenc_config_init(static_cast<astcenc_profile>(profile), bx, by, 1, ASTCENC_PRE_FASTEST,
                            ASTCENC_FLG_DECOMPRESS_ONLY, &config) != ASTCENC_SUCCESS) return nullptr;
    astcenc_context* context = nullptr;
    if (astcenc_context_alloc(&config, threads, &context) != ASTCENC_SUCCESS) return nullptr;
    gContexts[key] = context;
    return context;
}

template <typename F>
void ParallelFor(unsigned threads, F&& body) {
    std::vector<std::thread> pool;
    for (unsigned t = 1; t < threads; t++) pool.emplace_back([&body, t] { body(t); });
    body(0);
    for (auto& t : pool) t.join();
}

bool Decode(astcenc_context* context, unsigned threads, const uint8_t* src, size_t srcLen, int w, int h, bool half, void* dst) {
    astcenc_image image{};
    image.dim_x = w;
    image.dim_y = h;
    image.dim_z = 1;
    image.data_type = half ? ASTCENC_TYPE_F16 : ASTCENC_TYPE_U8;
    void* slice = dst;
    image.data = &slice;
    const astcenc_swizzle swizzle{ASTCENC_SWZ_R, ASTCENC_SWZ_G, ASTCENC_SWZ_B, ASTCENC_SWZ_A};
    std::atomic<bool> ok{true};
    ParallelFor(threads, [&](unsigned t) {
        if (astcenc_decompress_image(context, src, srcLen, &image, &swizzle, t) != ASTCENC_SUCCESS) ok = false;
    });
    astcenc_decompress_reset(context);
    return ok;
}

void EncodeBc7(unsigned threads, const uint8_t* rgba, int w, int h, uint8_t* dst) {
    const int bw = (w + 3) / 4, bh = (h + 3) / 4;
    std::atomic<int> nextRow{0};
    ParallelFor(threads, [&](unsigned) {
        bc7enc_compress_block_params params;
        bc7enc_compress_block_params_init(&params);
        bc7enc_compress_block_params_init_linear_weights(&params);
        params.m_max_partitions_mode = 16;
        uint8_t block[64];
        for (int row = nextRow++; row < bh; row = nextRow++) {
            for (int col = 0; col < bw; col++) {
                for (int y = 0; y < 4; y++) {
                    int sy = row * 4 + y < h ? row * 4 + y : h - 1;
                    for (int x = 0; x < 4; x++) {
                        int sx = col * 4 + x < w ? col * 4 + x : w - 1;
                        std::memcpy(block + (y * 4 + x) * 4, rgba + (static_cast<size_t>(sy) * w + sx) * 4, 4);
                    }
                }
                bc7enc_compress_block(dst + (static_cast<size_t>(row) * bw + col) * 16, block, &params);
            }
        }
    });
}

}  // namespace

// Converts a whole texture: imageCount images, each with mipCount levels, tightly packed in both buffers.
// profile: 0 LDR sRGB, 1 LDR linear, 3 HDR (astcenc_profile). Returns 0 or a negative error.
VLTEX_API int vltex_transcode(const uint8_t* src, int64_t srcLen, int width, int height, int mipCount, int imageCount,
                              int blockX, int blockY, int profile, int outFormat, uint8_t* dst, int64_t dstLen, int threads) {
    if (!src || !dst || width <= 0 || height <= 0 || mipCount <= 0 || imageCount <= 0) return -1;
    std::lock_guard<std::mutex> guard(gLock);
    if (!gBc7Ready) {
        bc7enc_compress_block_init();
        gBc7Ready = true;
    }
    const unsigned maxThreads = threads < 1 ? 1u : (threads > 64 ? 64u : static_cast<unsigned>(threads));
    // The context keeps the thread count it was created with, so always create it for the maximum.
    astcenc_context* context = GetContext(blockX, blockY, profile, 64);
    if (!context) return -2;

    std::vector<uint8_t> rgba;
    int64_t in = 0, out = 0;
    for (int image = 0; image < imageCount; image++) {
        for (int mip = 0; mip < mipCount; mip++) {
            const int w = (width >> mip) > 0 ? width >> mip : 1;
            const int h = (height >> mip) > 0 ? height >> mip : 1;
            const int64_t inSize = static_cast<int64_t>((w + blockX - 1) / blockX) * ((h + blockY - 1) / blockY) * 16;
            const int64_t pixels = static_cast<int64_t>(w) * h;
            const int64_t outSize = outFormat == OUT_BC7 ? static_cast<int64_t>((w + 3) / 4) * ((h + 3) / 4) * 16
                                  : outFormat == OUT_RGBA16F ? pixels * 8 : pixels * 4;
            if (in + inSize > srcLen) return -3;
            if (out + outSize > dstLen) return -4;
            const unsigned useThreads = pixels < 16384 ? 1u : maxThreads;
            void* target = dst + out;
            if (outFormat == OUT_BC7) {
                rgba.resize(static_cast<size_t>(pixels * 4));
                target = rgba.data();
            }
            if (!Decode(context, useThreads, src + in, static_cast<size_t>(inSize), w, h, outFormat == OUT_RGBA16F, target)) return -5;
            if (outFormat == OUT_BC7) EncodeBc7(useThreads, rgba.data(), w, h, dst + out);
            in += inSize;
            out += outSize;
        }
    }
    return out == dstLen ? 0 : -6;
}
