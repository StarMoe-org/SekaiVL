package com.resekai.player;

import android.content.ContentResolver;
import android.content.ContentValues;
import android.content.Context;
import android.media.Image;
import android.media.MediaCodec;
import android.media.MediaCodecInfo;
import android.media.MediaFormat;
import android.media.MediaMuxer;
import android.net.Uri;
import android.os.Build;
import android.os.Environment;
import android.os.ParcelFileDescriptor;
import android.provider.MediaStore;

import java.io.BufferedInputStream;
import java.io.File;
import java.io.FileInputStream;
import java.io.IOException;
import java.io.InputStream;
import java.nio.ByteBuffer;
import java.util.ArrayList;

/**
 * Hardware H.264 + AAC into an MP4. The sound is encoded first, so both tracks are known when the video starts.
 * All calls come from one worker thread.
 */
public final class ReSekaiVideoEncoder {
    private static final long TIMEOUT_US = 10000;

    private static final class Sample {
        byte[] data;
        long timeUs;
    }

    private final Context context;
    private MediaCodec video;
    private MediaMuxer muxer;
    private ParcelFileDescriptor descriptor;
    private Uri uri;
    private File file;
    private MediaFormat audioFormat;
    private final ArrayList<Sample> audio = new ArrayList<>();
    private int audioNext;
    private int audioTrack = -1;
    private int videoTrack = -1;
    private int width;
    private int height;
    private int fps;
    private boolean published;
    private long lastVideoTimeUs;
    private byte[] row = new byte[0];

    public ReSekaiVideoEncoder(Context context) {
        this.context = context;
    }

    /** Returns the place the user finds the video at; folder is the gallery folder, as Movies/SekaiVL. */
    public String start(String folder, String name, int width, int height, int fps, int bitRate, String wavPath) throws IOException {
        this.width = width;
        this.height = height;
        this.fps = fps;
        if (wavPath != null && wavPath.length() > 0) {
            encodeAudio(wavPath);
        }

        video = MediaCodec.createEncoderByType(MediaFormat.MIMETYPE_VIDEO_AVC);
        video.configure(videoFormat(video, width, height, fps, bitRate), null, null, MediaCodec.CONFIGURE_FLAG_ENCODE);
        video.start();

        if (Build.VERSION.SDK_INT >= 29) {
            ContentValues values = new ContentValues();
            values.put(MediaStore.Video.Media.DISPLAY_NAME, name + ".mp4");
            values.put(MediaStore.Video.Media.MIME_TYPE, "video/mp4");
            values.put(MediaStore.Video.Media.RELATIVE_PATH, folder);
            values.put(MediaStore.Video.Media.IS_PENDING, 1);
            ContentResolver resolver = context.getContentResolver();
            uri = resolver.insert(MediaStore.Video.Media.EXTERNAL_CONTENT_URI, values);
            if (uri == null) throw new IOException("MediaStore insert failed");
            descriptor = resolver.openFileDescriptor(uri, "rw");
            if (descriptor == null) throw new IOException("MediaStore open failed");
            muxer = new MediaMuxer(descriptor.getFileDescriptor(), MediaMuxer.OutputFormat.MUXER_OUTPUT_MPEG_4);
            return folder + "/" + name + ".mp4";
        }
        file = new File(context.getExternalFilesDir(Environment.DIRECTORY_MOVIES), name + ".mp4");
        muxer = new MediaMuxer(file.getAbsolutePath(), MediaMuxer.OutputFormat.MUXER_OUTPUT_MPEG_4);
        return file.getAbsolutePath();
    }

    /** One NV12 frame, tightly packed, top row first. */
    public void writeFrame(ByteBuffer nv12, int index) throws IOException {
        int input;
        while ((input = video.dequeueInputBuffer(TIMEOUT_US)) < 0) {
            drainVideo(false);
        }
        // The buffer and the image are two views of the same input; asking for one invalidates the other.
        ByteBuffer buffer = video.getInputBuffer(input);
        int size = buffer != null ? buffer.capacity() : width * height * 3 / 2;
        Image image = video.getInputImage(input);
        if (image == null) throw new IOException("encoder gives no input image");
        fill(image, nv12);
        video.queueInputBuffer(input, 0, size, index * 1000000L / fps, 0);
        drainVideo(false);
    }

    /** Asks the encoder itself: the declared limits are often lower than what it takes. */
    public static boolean canEncode(int width, int height) {
        MediaCodec codec = null;
        try {
            codec = MediaCodec.createEncoderByType(MediaFormat.MIMETYPE_VIDEO_AVC);
            codec.configure(videoFormat(codec, width, height, 30, width * height * 4), null, null, MediaCodec.CONFIGURE_FLAG_ENCODE);
            return true;
        } catch (IOException | RuntimeException e) {
            return false;
        } finally {
            if (codec != null) codec.release();
        }
    }

    private static MediaFormat videoFormat(MediaCodec codec, int width, int height, int fps, int bitRate) {
        MediaFormat format = MediaFormat.createVideoFormat(MediaFormat.MIMETYPE_VIDEO_AVC, width, height);
        format.setInteger(MediaFormat.KEY_COLOR_FORMAT, inputColor(codec));
        format.setInteger(MediaFormat.KEY_BIT_RATE, bitRate);
        format.setInteger(MediaFormat.KEY_FRAME_RATE, fps);
        format.setInteger(MediaFormat.KEY_I_FRAME_INTERVAL, 1);
        if (Build.VERSION.SDK_INT >= 24) {
            format.setInteger(MediaFormat.KEY_COLOR_STANDARD, MediaFormat.COLOR_STANDARD_BT709);
            format.setInteger(MediaFormat.KEY_COLOR_RANGE, MediaFormat.COLOR_RANGE_LIMITED);
            format.setInteger(MediaFormat.KEY_COLOR_TRANSFER, MediaFormat.COLOR_TRANSFER_SDR_VIDEO);
        }
        return format;
    }

    /** NV12 where the encoder takes it: some encoders read the flexible format as an empty picture. */
    private static int inputColor(MediaCodec codec) {
        for (int color : codec.getCodecInfo().getCapabilitiesForType(MediaFormat.MIMETYPE_VIDEO_AVC).colorFormats) {
            if (color == MediaCodecInfo.CodecCapabilities.COLOR_FormatYUV420SemiPlanar) return color;
        }
        return MediaCodecInfo.CodecCapabilities.COLOR_FormatYUV420Flexible;
    }

    public void finish() throws IOException {
        int input;
        while ((input = video.dequeueInputBuffer(TIMEOUT_US)) < 0) {
            drainVideo(false);
        }
        video.queueInputBuffer(input, 0, 0, 0, MediaCodec.BUFFER_FLAG_END_OF_STREAM);
        drainVideo(true);
        // Stopped early: the sound ends with the picture.
        writeAudioUntil(lastVideoTimeUs + 1000000L / fps);
        muxer.stop();
        if (uri != null) {
            closeDescriptor();
            ContentValues values = new ContentValues();
            values.put(MediaStore.Video.Media.IS_PENDING, 0);
            context.getContentResolver().update(uri, values, null, null);
        }
        published = true;
    }

    /** Always call; removes the file unless finish() succeeded. */
    public void release() {
        try {
            if (video != null) video.release();
        } catch (RuntimeException ignored) {
        }
        try {
            if (muxer != null) muxer.release();
        } catch (RuntimeException ignored) {
        }
        closeDescriptor();
        if (!published) {
            if (uri != null) context.getContentResolver().delete(uri, null, null);
            if (file != null) file.delete();
        }
        video = null;
        muxer = null;
        uri = null;
        file = null;
        audio.clear();
    }

    private void closeDescriptor() {
        try {
            if (descriptor != null) descriptor.close();
        } catch (IOException ignored) {
        }
        descriptor = null;
    }

    private void drainVideo(boolean untilEnd) throws IOException {
        MediaCodec.BufferInfo info = new MediaCodec.BufferInfo();
        while (true) {
            int output = video.dequeueOutputBuffer(info, untilEnd ? TIMEOUT_US : 0);
            if (output == MediaCodec.INFO_TRY_AGAIN_LATER) {
                if (!untilEnd) return;
            } else if (output == MediaCodec.INFO_OUTPUT_FORMAT_CHANGED) {
                videoTrack = muxer.addTrack(video.getOutputFormat());
                if (audioFormat != null) audioTrack = muxer.addTrack(audioFormat);
                muxer.start();
            } else if (output >= 0) {
                ByteBuffer data = video.getOutputBuffer(output);
                if ((info.flags & MediaCodec.BUFFER_FLAG_CODEC_CONFIG) == 0 && info.size > 0 && data != null) {
                    data.position(info.offset);
                    data.limit(info.offset + info.size);
                    lastVideoTimeUs = Math.max(lastVideoTimeUs, info.presentationTimeUs);
                    writeAudioUntil(info.presentationTimeUs);
                    muxer.writeSampleData(videoTrack, data, info);
                }
                boolean end = (info.flags & MediaCodec.BUFFER_FLAG_END_OF_STREAM) != 0;
                video.releaseOutputBuffer(output, false);
                if (end) return;
            }
        }
    }

    private void writeAudioUntil(long timeUs) {
        if (audioTrack < 0) return;
        MediaCodec.BufferInfo info = new MediaCodec.BufferInfo();
        while (audioNext < audio.size() && audio.get(audioNext).timeUs <= timeUs) {
            Sample sample = audio.get(audioNext);
            audio.set(audioNext, null);
            audioNext++;
            info.set(0, sample.data.length, sample.timeUs, MediaCodec.BUFFER_FLAG_KEY_FRAME);
            muxer.writeSampleData(audioTrack, ByteBuffer.wrap(sample.data), info);
        }
    }

    private void fill(Image image, ByteBuffer nv12) {
        Image.Plane[] planes = image.getPlanes();
        copyPlane(nv12, 0, width, height, planes[0].getBuffer(), planes[0].getRowStride());

        ByteBuffer u = planes[1].getBuffer();
        ByteBuffer v = planes[2].getBuffer();
        int rowStride = planes[1].getRowStride();
        int pixelStride = planes[1].getPixelStride();
        int chroma = width * height;
        int halfWidth = width / 2;
        int halfHeight = height / 2;
        if (pixelStride == 2 && interleavedUv(u, v)) {
            for (int y = 0; y < halfHeight; y++) {
                // The U view ends one byte before the last V.
                int length = Math.min(width, u.capacity() - y * rowStride);
                copyRow(nv12, chroma + y * width, u, y * rowStride, length);
            }
            v.put((halfHeight - 1) * rowStride + (halfWidth - 1) * 2, nv12.get(chroma + halfHeight * width - 1));
            return;
        }
        int vRowStride = planes[2].getRowStride();
        int vPixelStride = planes[2].getPixelStride();
        for (int y = 0; y < halfHeight; y++) {
            for (int x = 0; x < halfWidth; x++) {
                int source = chroma + y * width + x * 2;
                u.put(y * rowStride + x * pixelStride, nv12.get(source));
                v.put(y * vRowStride + x * vPixelStride, nv12.get(source + 1));
            }
        }
    }

    /** True when the V plane is the U plane shifted by one byte (NV12). */
    private static boolean interleavedUv(ByteBuffer u, ByteBuffer v) {
        byte before = u.get(1);
        u.put(1, (byte) 0x5a);
        boolean first = v.get(0) == 0x5a;
        u.put(1, (byte) 0x25);
        boolean second = v.get(0) == 0x25;
        u.put(1, before);
        return first && second;
    }

    private void copyPlane(ByteBuffer source, int offset, int rowBytes, int rows, ByteBuffer target, int stride) {
        for (int y = 0; y < rows; y++) {
            copyRow(source, offset + y * rowBytes, target, y * stride, rowBytes);
        }
    }

    private void copyRow(ByteBuffer source, int from, ByteBuffer target, int to, int length) {
        if (row.length < length) row = new byte[length];
        source.position(from);
        source.get(row, 0, length);
        target.position(to);
        target.put(row, 0, length);
    }

    private void encodeAudio(String wavPath) throws IOException {
        try (InputStream in = new BufferedInputStream(new FileInputStream(wavPath), 1 << 16)) {
            byte[] header = new byte[44];
            readFully(in, header, header.length);
            int sampleRate = (header[24] & 255) | (header[25] & 255) << 8 | (header[26] & 255) << 16 | (header[27] & 255) << 24;

            MediaFormat format = MediaFormat.createAudioFormat(MediaFormat.MIMETYPE_AUDIO_AAC, sampleRate, 2);
            format.setInteger(MediaFormat.KEY_AAC_PROFILE, MediaCodecInfo.CodecProfileLevel.AACObjectLC);
            format.setInteger(MediaFormat.KEY_BIT_RATE, 256000);
            format.setInteger(MediaFormat.KEY_MAX_INPUT_SIZE, 16384);
            MediaCodec codec = MediaCodec.createEncoderByType(MediaFormat.MIMETYPE_AUDIO_AAC);
            try {
                codec.configure(format, null, null, MediaCodec.CONFIGURE_FLAG_ENCODE);
                codec.start();
                MediaCodec.BufferInfo info = new MediaCodec.BufferInfo();
                byte[] chunk = new byte[8192];
                long frames = 0;
                boolean inputDone = false;
                while (true) {
                    if (!inputDone) {
                        int input = codec.dequeueInputBuffer(TIMEOUT_US);
                        if (input >= 0) {
                            ByteBuffer buffer = codec.getInputBuffer(input);
                            buffer.clear();
                            int count = readFully(in, chunk, Math.min(chunk.length, buffer.remaining() & ~3));
                            long timeUs = frames * 1000000L / sampleRate;
                            if (count <= 0) {
                                inputDone = true;
                                codec.queueInputBuffer(input, 0, 0, timeUs, MediaCodec.BUFFER_FLAG_END_OF_STREAM);
                            } else {
                                buffer.put(chunk, 0, count);
                                codec.queueInputBuffer(input, 0, count, timeUs, 0);
                                frames += count / 4;
                            }
                        }
                    }
                    int output = codec.dequeueOutputBuffer(info, inputDone ? TIMEOUT_US : 0);
                    if (output == MediaCodec.INFO_OUTPUT_FORMAT_CHANGED) {
                        audioFormat = codec.getOutputFormat();
                    } else if (output >= 0) {
                        ByteBuffer data = codec.getOutputBuffer(output);
                        if ((info.flags & MediaCodec.BUFFER_FLAG_CODEC_CONFIG) == 0 && info.size > 0 && data != null) {
                            Sample sample = new Sample();
                            sample.data = new byte[info.size];
                            sample.timeUs = info.presentationTimeUs;
                            data.position(info.offset);
                            data.get(sample.data);
                            audio.add(sample);
                        }
                        boolean end = (info.flags & MediaCodec.BUFFER_FLAG_END_OF_STREAM) != 0;
                        codec.releaseOutputBuffer(output, false);
                        if (end) break;
                    }
                }
            } finally {
                codec.release();
            }
        }
    }

    private static int readFully(InputStream in, byte[] target, int length) throws IOException {
        int total = 0;
        while (total < length) {
            int n = in.read(target, total, length - total);
            if (n < 0) break;
            total += n;
        }
        return total & ~3;
    }
}
