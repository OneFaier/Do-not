Shader "Escalade/Carreaux blancs"
{
    Properties
    {
        _BaseColor ("Carreau", Color) = (1,1,1,1)
        _JointColor ("Joint", Color) = (0.56,0.63,0.69,1)
        _TileSize ("Côté en unités Unity", Float) = 1
        _JointWidth ("Largeur du joint", Range(0.002, 0.08)) = 0.018
        [HideInInspector] _Cull ("Cull", Float) = 2
        [HideInInspector] _ZWrite ("ZWrite", Float) = 1
        [HideInInspector] _BaseMap ("Base", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Tags { "LightMode"="UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor, _JointColor;
                float _TileSize, _JointWidth;
            CBUFFER_END

            struct Varyings
            {
                float4 clipPos : SV_POSITION;
                float3 world : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
                half fog : TEXCOORD2;
            };

            Varyings Vert(float4 positionOS : POSITION, float3 normalOS : NORMAL)
            {
                Varyings o;
                o.world = TransformObjectToWorld(positionOS.xyz);
                o.clipPos = TransformWorldToHClip(o.world);
                o.normalWS = TransformObjectToWorldNormal(normalOS);
                o.fog = ComputeFogFactor(o.clipPos.z);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 n = normalize(i.normalWS);
                float3 axis = abs(n);
                float2 uv = axis.y > 0.707 ? i.world.xz : (axis.x > 0.707 ? i.world.zy : i.world.xy);
                float unit = max(_TileSize, 0.001);
                uv /= unit;
                float2 dist = abs(frac(uv + 0.5) - 0.5);
                float2 pixel = max(fwidth(uv), 0.00001);
                float width = _JointWidth / unit;
                float2 joint = saturate(0.5 + (width * 0.5 - dist) / pixel) * saturate(width / pixel);
                half3 tint = lerp(_BaseColor.rgb, _JointColor.rgb, max(joint.x, joint.y));
                Light sun = GetMainLight(TransformWorldToShadowCoord(i.world));
                half3 light = 0.68 + 0.32 * saturate(dot(n, sun.direction)) * sun.color * sun.shadowAttenuation;
                return half4(MixFog(tint * light, i.fog), 1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
