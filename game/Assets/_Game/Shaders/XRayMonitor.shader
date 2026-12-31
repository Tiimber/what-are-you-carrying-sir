// Turns material thickness into the false-colour picture on the operator's monitor.
Shader "Wayc/XRayMonitor"
{
    Properties
    {
        [NoScaleOffset] _Scan ("Scan", 2D) = "black" {}
        _Visible ("Visible materials (metal, organic, liquid, other)", Vector) = (1, 1, 1, 1)
        _Background ("Background", Color) = (0.93, 0.96, 0.98, 1)
        // How strongly each material absorbs red, green and blue. What is not absorbed is what you see.
        _Metal ("Metal absorption", Vector) = (7.5, 4.9, 1.7, 0)
        _Organic ("Organic absorption", Vector) = (0.16, 1.15, 3.6, 0)
        _Liquid ("Liquid absorption", Vector) = (2.3, 0.35, 1.7, 0)
        _Other ("Other absorption", Vector) = (1.15, 0.72, 0.5, 0)
        _Edge ("Edge enhancement", Range(0, 4)) = 1.4
        _Noise ("Detector noise", Range(0, 0.1)) = 0.018
        _Brightness ("Screen brightness", Range(0, 2)) = 1.12
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }
        Pass
        {
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_Scan); SAMPLER(sampler_Scan);
            CBUFFER_START(UnityPerMaterial)
                float4 _Scan_TexelSize;
                float4 _Visible, _Background, _Metal, _Organic, _Liquid, _Other;
                float _Edge, _Noise, _Brightness;
            CBUFFER_END

            struct Attributes { float4 position : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 position : SV_POSITION; float2 uv : TEXCOORD0; };

            Varyings Vert(Attributes i)
            {
                Varyings o;
                o.position = TransformObjectToHClip(i.position.xyz);
                o.uv = i.uv;
                return o;
            }

            float3 Absorbed(float2 uv)
            {
                float4 t = abs(SAMPLE_TEXTURE2D_LOD(_Scan, sampler_Scan, uv, 0)) * _Visible;
                return t.r * _Metal.rgb + t.g * _Organic.rgb + t.b * _Liquid.rgb + t.a * _Other.rgb;
            }

            float4 Frag(Varyings i) : SV_Target
            {
                float2 step = _Scan_TexelSize.xy * 1.5;
                float3 centre = Absorbed(i.uv);
                float3 around = (Absorbed(i.uv + float2(step.x, 0)) + Absorbed(i.uv - float2(step.x, 0))
                               + Absorbed(i.uv + float2(0, step.y)) + Absorbed(i.uv - float2(0, step.y))) * 0.25;
                // Compared after compression, so a faint seam in a shirt counts as much as a step in steel.
                float3 edge = centre / (1 + centre) - around / (1 + around);
                float3 absorbed = max(0, centre + edge * _Edge * (1 + centre));

                float3 colour = _Background.rgb * exp(-absorbed);
                float2 cell = floor(i.uv * _Scan_TexelSize.zw * 0.5);
                float noise = frac(sin(dot(cell, float2(12.9898, 78.233))) * 43758.5453) - 0.5;
                colour *= 1 + noise * _Noise;
                return float4(saturate(colour) * _Brightness, 1);
            }
            ENDHLSL
        }
    }
}
