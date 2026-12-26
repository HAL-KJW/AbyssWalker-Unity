Shader "AbyssWalker/Dev/Dark Comic Projectile"
{
    Properties
    {
        [MainColor] _BaseColor ("탄환 색", Color) = (1,.15,.07,1)
        _Ink ("테두리", Color) = (.055,.012,.045,1)
        [HDR] _Core ("중심", Color) = (1,.91,.67,1)
        _Rim ("먹선 두께", Range(0,.7)) = .49
        _Radius ("중심 크기", Range(0,1)) = .52
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            HLSLPROGRAM
            #pragma editor_sync_compilation
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor, _Ink, _Core;
                float _Rim, _Radius;
            CBUFFER_END

            struct Varyings { float4 positionCS : SV_POSITION; float facing : TEXCOORD0; };

            Varyings Vert(float3 p : POSITION, float3 n : NORMAL)
            {
                Varyings o;
                float3 world = TransformObjectToWorld(p);
                o.positionCS = TransformWorldToHClip(world);
                o.facing = dot(TransformObjectToWorldNormal(n), GetWorldSpaceNormalizeViewDir(world));
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float core = 1 - .56 * _Radius;
                float3 body = lerp(_Ink.rgb, _BaseColor.rgb, smoothstep(_Rim - .07, _Rim + .07, i.facing));
                return half4(lerp(body, _Core.rgb, smoothstep(core - .05, core + .05, i.facing)), 1);
            }
            ENDHLSL
        }
    }
}
