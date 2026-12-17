Shader "AbyssWalker/Oblivion Stone"
{
    Properties
    {
        [MainTexture] _BaseMap ("베이크한 표면", 2D) = "white" {}
        [HDR] [MainColor] _BaseColor ("색과 밝기", Color) = (1, 1, 1, 1)
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("뒷면 제거", Float) = 2
        [Toggle(_ACTOR_SHADOWS)] _Receive ("캐릭터 그림자", Float) = 0
        _ShadowStrength ("그림자 농도", Range(0, 1)) = 0.65
        [Toggle(_FACET_LIGHT)] _Facet ("독립 소품 면 조명", Float) = 0
        _Ambient ("소품 그늘 밝기", Range(0, 1)) = 0.25
        [Toggle(_FADE_OBSTACLES)] _Fade ("주인공 가림 완화", Float) = 0
        _Feather ("가장자리 폭", Range(0.01, 2)) = 0.6
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Cull [_Cull]

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);
        float4 _RoomFocus;

        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            half _ShadowStrength, _Ambient;
            float _Feather;
        CBUFFER_END

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float3 positionWS : TEXCOORD0;
            float2 uv : TEXCOORD1;
        };

        Varyings Vert(float3 positionOS : POSITION, float2 uv : TEXCOORD0)
        {
            Varyings o;
            o.positionWS = TransformObjectToWorld(positionOS);
            o.positionCS = TransformWorldToHClip(o.positionWS);
            o.uv = TRANSFORM_TEX(uv, _BaseMap);
            return o;
        }

        void ClipObstacle(Varyings i)
        {
            #if defined(_FADE_OBSTACLES)
            // 주인공을 향한 시선 위에서 카메라 쪽에 놓인 픽셀만 비운다.
            float3 ray = _RoomFocus.xyz - GetCameraPositionWS();
            float3 offset = i.positionWS - GetCameraPositionWS();
            float depth = dot(offset, ray) / max(dot(ray, ray), 0.0001);
            if (_RoomFocus.w > 0 && depth > 0 && depth < 1)
            {
                float radius = length(offset - depth * ray) / depth;
                float opacity = smoothstep(_RoomFocus.w, _RoomFocus.w + _Feather, radius);
                clip(opacity - InterleavedGradientNoise(i.positionCS.xy, 0));
            }
            #endif
        }
        ENDHLSL

        Pass
        {
            Tags { "LightMode"="UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma shader_feature_local_fragment _FADE_OBSTACLES
            #pragma shader_feature_local_fragment _ACTOR_SHADOWS
            #pragma shader_feature_local_fragment _FACET_LIGHT
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            half4 Frag(Varyings i) : SV_Target
            {
                ClipObstacle(i);
                half3 color = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb * _BaseColor.rgb;
                #if defined(_FACET_LIGHT)
                // 위치가 바뀌는 석함은 면 방향에 따라 명암을 준다.
                float3 n = normalize(cross(ddx(i.positionWS), ddy(i.positionWS)));
                n = faceforward(n, -GetWorldSpaceViewDir(i.positionWS), n);
                color *= lerp(_Ambient, 1.0h, saturate(dot(n, GetMainLight().direction)));
                #endif
                #if defined(_ACTOR_SHADOWS)
                float4 coord = TransformWorldToShadowCoord(i.positionWS, false);
                half shadow = GetMainLight(coord, true, false).shadowAttenuation;
                color *= lerp(1.0h, shadow, _ShadowStrength * (1.0h - GetMainLightShadowFade(i.positionWS)));
                #endif
                return half4(color, 1);
            }
            ENDHLSL
        }

        Pass
        {
            Tags { "LightMode"="ShadowCaster" }
            ColorMask 0
            HLSLPROGRAM
            #pragma vertex ShadowVert
            #pragma fragment ShadowFrag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection, _LightPosition;
            float4 ShadowVert(float3 positionOS : POSITION) : SV_POSITION
            {
                float3 p = TransformObjectToWorld(positionOS);
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                float3 lightDir = normalize(_LightPosition - p);
                #else
                float3 lightDir = _LightDirection;
                #endif
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(p, float3(0,0,0), lightDir)));
            }
            half4 ShadowFrag() : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Tags { "LightMode"="DepthOnly" }
            ColorMask 0
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Depth
            #pragma shader_feature_local_fragment _FADE_OBSTACLES
            half4 Depth(Varyings i) : SV_Target
            {
                ClipObstacle(i);
                return 0;
            }
            ENDHLSL
        }
    }
}
