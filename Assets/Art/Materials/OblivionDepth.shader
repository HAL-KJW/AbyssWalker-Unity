Shader "AbyssWalker/Oblivion Depth"
{
    Properties
    {
        [MainTexture] _BaseMap ("안개", 2D) = "white" {}
        [HDR] _MistColor ("밝은 안개", Color) = (1, 1, 1, 1)
        [HDR] _DarkMist ("어두운 안개", Color) = (1, 1, 1, 1)
        _Thin ("어두운 안개 기준", Range(0, 1)) = 0.012
        _Thick ("밝은 안개 기준", Range(0, 1)) = 0.042
        [HDR] _StoneColor ("돌 색", Color) = (1, 1, 1, 1)
        _Haze ("최소 안개", Range(0,1)) = 0
        _MistPlane ("안개 기준 높이 (로컬 m)", Float) = -4
        _MistSpan ("안개 UV 폭 (m)", Float) = 105
        _Start ("시작 높이", Float) = -1
        _End ("잠기는 높이", Float) = -20
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _MistColor, _DarkMist, _StoneColor;
                half _Haze, _Thin, _Thick;
                float _Start, _End, _MistPlane, _MistSpan;
            CBUFFER_END

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 mist : TEXCOORD0;
                half4 stone : TEXCOORD1;
            };

            Varyings Vert(float3 positionOS : POSITION, float2 uv : TEXCOORD0, half4 color : COLOR)
            {
                Varyings o;
                float3 positionWS = TransformObjectToWorld(positionOS);
                o.positionCS = TransformWorldToHClip(positionWS);
                // 절벽과 원경이 같은 시선에서 같은 안개를 읽도록 투영한다.
                float3 eye = TransformWorldToObjectDir(GetWorldSpaceViewDir(positionWS), false);
                float height = max(eye.y, 0.001);
                float2 shift = eye.xz * ((_MistPlane - positionOS.y) / max(_MistSpan, 0.001));
                o.mist = float3(uv * height + shift, height);
                // 정점 알파에 원본의 파편별 소실 정도를 보관한다.
                half depth = smoothstep(-_Start, -_End, -positionOS.y);
                o.stone.rgb = PositivePow(color.rgb, 2.2) * _StoneColor.rgb;
                o.stone.a = (1 - _Haze) * (1 - depth) * color.a;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 uv = i.mist.xy / i.mist.z;
                half3 fog = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, TRANSFORM_TEX(uv, _BaseMap)).rgb;
                half density = smoothstep(_Thin, max(_Thin + 0.001h, _Thick), Luminance(fog));
                fog *= lerp(_DarkMist.rgb, _MistColor.rgb, density);
                return half4(lerp(fog, i.stone.rgb, i.stone.a), 1);
            }
            ENDHLSL
        }
    }
}
