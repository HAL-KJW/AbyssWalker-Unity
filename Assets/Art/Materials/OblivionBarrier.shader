Shader "AbyssWalker/Oblivion Barrier"
{
    Properties
    {
        [HDR] _Color ("봉인 색", Color) = (0.22, 0.58, 1, 0.55)
        _Height ("빛이 사라지는 높이", Range(0.01, 1)) = 0.8
        _Line ("경계선 두께", Range(0.001, 0.1)) = 0.02
        _Bands ("빛줄기 수", Range(1, 100)) = 30
        _Speed ("흐르는 속도", Range(0, 2)) = 0.6
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Cull Off
            ZWrite Off
            Blend SrcAlpha One
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float _Height, _Line, _Bands, _Speed;
            CBUFFER_END

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(float3 positionOS : POSITION, float2 uv : TEXCOORD0)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(positionOS);
                o.uv = uv;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float x = i.uv.x * _Bands;
                float y = i.uv.y;
                float light = 1 - smoothstep(0, _Line, y);
                float waves = sin(x + _Time.y * _Speed) * sin(x * 3 - _Time.y * _Speed);
                float falloff = saturate(1 - y / _Height);
                return half4(_Color.rgb, _Color.a * (light + falloff * falloff * (0.24 + 0.16 * waves)));
            }
            ENDHLSL
        }
    }
}
