// Final pass of the video renderer: adds the stage fade and packs the frame for encoding.
// Pass 0: RGBA, opaque. Pass 1: NV12 (BT.709, limited range, top row first) packed four bytes per texel.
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
        float4 _VLSourceSize; // w, h, 1/w, 1/h

        struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

        v2f vert(appdata_img v)
        {
            v2f o;
            o.pos = UnityObjectToClipPos(v.vertex);
            o.uv = v.texcoord;
            return o;
        }

        float3 Frame(float2 uv)
        {
            float3 c = saturate(tex2Dlod(_MainTex, float4(uv, 0, 0)).rgb);
            return lerp(c, _VLFade.rgb, saturate(_VLFade.a));
        }
        ENDCG

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            float4 frag(v2f i) : SV_Target { return float4(Frame(i.uv), 1.0); }
            ENDCG
        }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            float Luma(float3 c) { return dot(c, float3(0.2126, 0.7152, 0.0722)); }

            float LumaByte(float2 uv) { return (16.0 + 219.0 * Luma(Frame(uv))) / 255.0; }

            float2 ChromaBytes(float2 uv)
            {
                float3 c = Frame(uv);
                float y = Luma(c);
                return (128.0 + 224.0 * float2((c.b - y) / 1.8556, (c.r - y) / 1.5748)) / 255.0;
            }

            float4 frag(v2f i) : SV_Target
            {
                float w = _VLSourceSize.x, h = _VLSourceSize.y;
                float iw = _VLSourceSize.z, ih = _VLSourceSize.w;
                float2 p = floor(i.uv * float2(w * 0.25, h * 1.5));
                if (p.y < h)
                {
                    float v = 1.0 - (p.y + 0.5) * ih;
                    float x = p.x * 4.0;
                    return float4(LumaByte(float2((x + 0.5) * iw, v)), LumaByte(float2((x + 1.5) * iw, v)),
                                  LumaByte(float2((x + 2.5) * iw, v)), LumaByte(float2((x + 3.5) * iw, v)));
                }
                float cy = p.y - h;
                float cv = 1.0 - (cy * 2.0 + 1.0) * ih;
                float cx = p.x * 4.0;
                return float4(ChromaBytes(float2((cx + 1.0) * iw, cv)), ChromaBytes(float2((cx + 3.0) * iw, cv)));
            }
            ENDCG
        }
    }
    Fallback Off
}
