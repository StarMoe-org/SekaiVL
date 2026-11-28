// Final pass of the player: shrinks the (possibly supersampled) render to the output size with a box filter,
// adds the stage fade and packs the frame. Used for the screen, screenshots and videos.
// Pass 0: RGBA8 (dithered). Pass 1: NV12 (BT.709, limited range, top row first) packed four bytes per texel.
// Pass 2: RGBA16, for 16-bit PNG and 10-bit video.
Shader "Hidden/VLPlayer/Capture"
{
    Properties { _MainTex ("Source", 2D) = "black" {} }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always

        CGINCLUDE
        #include "UnityCG.cginc"
        #pragma target 3.0

        sampler2D _MainTex;
        float4 _VLFade;
        float4 _VLSourceSize; // w, h, 1/w, 1/h of the render
        float4 _VLOutputSize; // w, h, 1/w, 1/h of the output
        float4 _VLParams; // x: samples per axis, y: dither in output units, z: 1 = top row first

        struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

        v2f vert(appdata_img v)
        {
            v2f o;
            o.pos = UnityObjectToClipPos(v.vertex);
            o.uv = v.texcoord;
            return o;
        }

        // One output pixel: the average of the render over its footprint. With a whole-number scale the sample
        // points land on texel centres, so this is an exact box filter.
        float3 Resolve(float2 uv)
        {
            int n = (int)_VLParams.x;
            if (n <= 1) return tex2Dlod(_MainTex, float4(uv, 0, 0)).rgb;
            float3 sum = 0;
            float step = 1.0 / n;
            [loop] for (int y = 0; y < n; y++)
            {
                [loop] for (int x = 0; x < n; x++)
                {
                    float2 o = (float2(x, y) + 0.5) * step - 0.5;
                    sum += tex2Dlod(_MainTex, float4(uv + o * _VLOutputSize.zw, 0, 0)).rgb;
                }
            }
            return sum / (n * n);
        }

        float3 Frame(float2 uv)
        {
            return lerp(Resolve(uv), _VLFade.rgb, saturate(_VLFade.a));
        }

        // Interleaved gradient noise, two of them for a triangular distribution in [-1, 1].
        float Noise(float2 p)
        {
            float a = frac(52.9829189 * frac(dot(p, float2(0.06711056, 0.00583715))));
            float b = frac(52.9829189 * frac(dot(p + float2(37.0, 17.0), float2(0.06711056, 0.00583715))));
            return a + b - 1.0;
        }

        float2 OutUv(float2 uv)
        {
            return _VLParams.z > 0.5 ? float2(uv.x, 1.0 - uv.y) : uv;
        }
        ENDCG

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            float4 frag(v2f i) : SV_Target
            {
                float3 c = Frame(OutUv(i.uv));
                c += Noise(floor(i.uv * _VLOutputSize.xy)) * _VLParams.y;
                return float4(saturate(c), 1.0);
            }
            ENDCG
        }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            float Luma(float3 c) { return dot(c, float3(0.2126, 0.7152, 0.0722)); }

            float LumaByte(float2 uv, float2 pixel)
            {
                return (16.0 + 219.0 * Luma(Frame(uv)) + Noise(pixel) * _VLParams.y * 255.0) / 255.0;
            }

            // The 2x2 block of output pixels whose top-left pixel centre is at uv.
            float2 ChromaBytes(float2 uv, float2 pixel)
            {
                float2 d = _VLOutputSize.zw;
                float3 c = (Frame(uv) + Frame(uv + float2(d.x, 0)) + Frame(uv - float2(0, d.y)) + Frame(uv + float2(d.x, -d.y))) * 0.25;
                float y = Luma(c);
                return (128.0 + 224.0 * float2((c.b - y) / 1.8556, (c.r - y) / 1.5748) + Noise(pixel) * _VLParams.y * 255.0) / 255.0;
            }

            float4 frag(v2f i) : SV_Target
            {
                float w = _VLOutputSize.x, h = _VLOutputSize.y;
                float iw = _VLOutputSize.z, ih = _VLOutputSize.w;
                float2 p = floor(i.uv * float2(w * 0.25, h * 1.5));
                if (p.y < h)
                {
                    float v = 1.0 - (p.y + 0.5) * ih;
                    float x = p.x * 4.0;
                    return float4(LumaByte(float2((x + 0.5) * iw, v), float2(x, p.y)), LumaByte(float2((x + 1.5) * iw, v), float2(x + 1.0, p.y)),
                                  LumaByte(float2((x + 2.5) * iw, v), float2(x + 2.0, p.y)), LumaByte(float2((x + 3.5) * iw, v), float2(x + 3.0, p.y)));
                }
                float cy = p.y - h;
                float cv = 1.0 - (cy * 2.0 + 0.5) * ih;
                float cx = p.x * 4.0;
                return float4(ChromaBytes(float2((cx + 0.5) * iw, cv), float2(cx, cy)), ChromaBytes(float2((cx + 2.5) * iw, cv), float2(cx + 2.0, cy)));
            }
            ENDCG
        }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            float4 frag(v2f i) : SV_Target { return float4(saturate(Frame(OutUv(i.uv))), 1.0); }
            ENDCG
        }
    }
    Fallback Off
}
