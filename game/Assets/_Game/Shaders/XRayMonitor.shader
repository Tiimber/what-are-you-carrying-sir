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
        _EdgeWidth ("Edge width in pixels", Range(0.5, 4)) = 1.5
        _Noise ("Detector noise", Range(0, 0.1)) = 0.018
        _Brightness ("Screen brightness", Range(0, 2)) = 1.12
        _Alarm ("Marks what absorbs more than this. 0 is off", Float) = 0
        _AlarmColour ("Alarm", Color) = (0.9, 0.05, 0.08, 1)
        _Grey ("No colours", Float) = 0
        _Mirror ("Mirrored", Float) = 0
        _Power ("Power", Float) = 1
        _Off ("Without a picture", Color) = (0.02, 0.04, 0.12, 1)
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        TEXTURE2D(_Scan); SAMPLER(sampler_Scan);
        CBUFFER_START(UnityPerMaterial)
            float4 _Scan_TexelSize;
            float4 _Visible, _Background, _Metal, _Organic, _Liquid, _Other, _AlarmColour, _Off;
            float _Edge, _EdgeWidth, _Noise, _Brightness, _Alarm, _Grey, _Mirror, _Power;
        CBUFFER_END

        struct Varyings { float4 position : SV_POSITION; float2 uv : TEXCOORD0; };

        // Covers a whole texture with one triangle.
        Varyings VertCover(uint id : SV_VertexID)
        {
            Varyings o;
            float2 corner = float2((id << 1) & 2, id & 2);
            o.position = float4(corner * 2 - 1, UNITY_NEAR_CLIP_VALUE, 1);
            #if UNITY_UV_STARTS_AT_TOP
            corner.y = 1 - corner.y;
            #endif
            o.uv = corner;
            return o;
        }

        float3 Absorbed(float2 uv)
        {
            float4 t = abs(SAMPLE_TEXTURE2D_LOD(_Scan, sampler_Scan, uv, 0)) * _Visible;
            return t.r * _Metal.rgb + t.g * _Organic.rgb + t.b * _Liquid.rgb + t.a * _Other.rgb;
        }

        float Density(float2 uv)
        {
            float4 t = abs(SAMPLE_TEXTURE2D_LOD(_Scan, sampler_Scan, uv, 0));
            return dot(t.r * _Metal.rgb + t.g * _Organic.rgb + t.b * _Liquid.rgb + t.a * _Other.rgb, 1.0 / 3);
        }

        float3 Picture(float2 uv)
        {
            if (_Mirror > 0.5) uv.x = 1 - uv.x;
            float2 pixel = _Scan_TexelSize.xy * _EdgeWidth;
            float3 centre = Absorbed(uv);
            float3 around = (Absorbed(uv + float2(pixel.x, 0)) + Absorbed(uv - float2(pixel.x, 0))
                           + Absorbed(uv + float2(0, pixel.y)) + Absorbed(uv - float2(0, pixel.y))) * 0.25;
            // Compared after compression, so a faint seam in a shirt counts as much as a step in steel.
            float3 edge = centre / (1 + centre) - around / (1 + around);
            float3 absorbed = max(0, centre + edge * _Edge * (1 + centre));

            float3 colour = _Background.rgb * exp(-absorbed);
            if (_Grey > 0.5) colour = pow(saturate(dot(colour, float3(0.33, 0.4, 0.27))), 1.25);
            float2 cell = floor(uv * _Scan_TexelSize.zw * 0.5);
            float noise = frac(sin(dot(cell, float2(12.9898, 78.233))) * 43758.5453) - 0.5;
            colour *= 1 + noise * _Noise;
            if (_Alarm > 0)
            {
                float dense = smoothstep(_Alarm * 0.96, _Alarm * 1.04, Density(uv));
                float2 place = uv * float2(7, 4.2);
                float stripes = step(0.5, frac((place.x + place.y) * 5 - _Time.y * 0.8));
                colour = lerp(colour, _AlarmColour.rgb, dense * (0.3 + 0.6 * stripes));
            }
            return lerp(_Off.rgb, saturate(colour) * _Brightness, _Power);
        }
        ENDHLSL

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            struct Attributes { float4 position : POSITION; float2 uv : TEXCOORD0; };

            Varyings Vert(Attributes i)
            {
                Varyings o;
                o.position = TransformObjectToHClip(i.position.xyz);
                o.uv = i.uv;
                return o;
            }

            float4 Frag(Varyings i) : SV_Target { return float4(Picture(i.uv), 1); }
            ENDHLSL
        }
        Pass
        {
            // The same picture into a texture, for prints and the small screen.
            Name "Picture"
            Tags { "LightMode" = "Picture" }
            Cull Off ZTest Always ZWrite Off

            HLSLPROGRAM
            #pragma vertex VertCover
            #pragma fragment Frag
            float4 Frag(Varyings i) : SV_Target { return float4(Picture(i.uv), 1); }
            ENDHLSL
        }
        Pass
        {
            // White where the alarm would mark something.
            Name "Dense"
            Tags { "LightMode" = "Dense" }
            Cull Off ZTest Always ZWrite Off

            HLSLPROGRAM
            #pragma vertex VertCover
            #pragma fragment Frag
            float4 Frag(Varyings i) : SV_Target { return Density(i.uv) > _Alarm ? 1 : 0; }
            ENDHLSL
        }
    }
}
