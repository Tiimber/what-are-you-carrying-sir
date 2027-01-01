// Adds up how much of each material a ray passes through. Front faces subtract their depth and back faces
// add it, so any closed mesh leaves exactly its thickness behind, in any draw order and without sorting.
// Red = metal, green = organic, blue = liquid, alpha = everything else.
Shader "Hidden/Wayc/XRayThickness"
{
    SubShader
    {
        Pass
        {
            Cull Off ZTest Always ZWrite Off
            Blend One One

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            float4x4 _XRayObject;
            float4x4 _XRayViewProjection;
            float4 _XRayMaterial;
            float3 _XRayOrigin;
            float3 _XRayDirection;
            // Whatever is closer than this has been peeled off.
            float _XRayPeel;

            struct Varyings { float4 position : SV_POSITION; float depth : TEXCOORD0; };

            Varyings Vert(float3 vertex : POSITION)
            {
                Varyings o;
                float3 world = mul(_XRayObject, float4(vertex, 1)).xyz;
                o.position = mul(_XRayViewProjection, float4(world, 1));
                o.depth = dot(world - _XRayOrigin, _XRayDirection);
                return o;
            }

            float4 Frag(Varyings i, bool front : SV_IsFrontFace) : SV_Target
            {
                // Moving surfaces down to the cut keeps every mesh closed, so there is nothing to patch.
                float depth = max(i.depth, _XRayPeel);
                return _XRayMaterial * (front ? -depth : depth);
            }
            ENDHLSL
        }
    }
}
