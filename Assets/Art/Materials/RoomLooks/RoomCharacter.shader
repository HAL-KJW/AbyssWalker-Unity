Shader "AbyssWalker/Dev/Room Character"
{
    Properties
    {
        [Toggle(_DARK_COMIC)] _DarkComic ("순수 ③ 먹선", Float) = 0
        [Toggle(_COLOR_COMIC)] _ColorComic ("③+⑦ 채색", Float) = 0
        [Enum(Real,0,Paint,1,Ink,2)] _Style ("표현 방식", Float) = 0
        _Fill ("그늘의 반사광", Color) = (0.55,0.59,0.73,1)
        _Shadow ("어두운 면", Color) = (0.055,0.045,0.11,1)
        _Edge ("가장자리 빛", Color) = (1,0.78,0.51,1)
        _Ink ("먹선", Color) = (0.02,0.014,0.043,1)
        _Diffuse ("바탕색 밝기", Range(0.2,3)) = 1
        _Normal ("표면 굴곡", Range(0,1.5)) = 1
        _Specular ("금속과 가면의 반사", Range(0,2)) = 1
        _Rim ("윤곽 빛", Range(0,2)) = 0.5
        _Width ("외곽선 두께 (1080p)", Range(0,4)) = 0
        _Hatch ("그늘 빗금", Range(0,1)) = 0
        [HideInInspector][MainTexture] _BaseMap ("원본", 2D) = "white" {}
        [HideInInspector] _BaseColor ("기본색", Color) = (1,1,1,1)
        [HideInInspector] _BumpMap ("법선", 2D) = "bump" {}
        [HideInInspector] _BumpScale ("법선 세기", Float) = 1
        [HideInInspector] _MetallicGlossMap ("금속과 매끈함", 2D) = "white" {}
        [HideInInspector] _Metallic ("금속성", Float) = 1
        [HideInInspector] _Smoothness ("매끈함", Float) = 1
        [HideInInspector] _EmissionColor ("피격", Color) = (0,0,0,1)
        [HideInInspector] _Cull ("뒷면", Float) = 2
        [HideInInspector] _BandAxis ("빛 방향", Vector) = (0,0,1,0)
        [HideInInspector] _Bands ("빛 위치와 폭", Vector) = (-10,0,10,2)
        [HideInInspector] _GroundY ("바닥 높이", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Cull [_Cull]

        HLSLINCLUDE
        #pragma editor_sync_compilation
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
        TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
        TEXTURE2D(_MetallicGlossMap); SAMPLER(sampler_MetallicGlossMap);

        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST, _BaseColor, _EmissionColor;
            float4 _Fill, _Shadow, _Edge, _Ink;
            float4 _BandAxis, _Bands;
            float _GroundY, _BumpScale, _Metallic, _Smoothness, _DarkComic, _ColorComic;
            float _Style, _Diffuse, _Normal, _Specular, _Rim, _Width, _Hatch;
        CBUFFER_END

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float3 p : TEXCOORD0;
            float2 uv : TEXCOORD1;
            half3 n : TEXCOORD2;
            half4 tangent : TEXCOORD3;
        };

        Varyings Vert(float3 vertex : POSITION, float2 uv : TEXCOORD0, float3 normal : NORMAL, float4 tangent : TANGENT)
        {
            Varyings o;
            o.p = TransformObjectToWorld(vertex);
            o.positionCS = TransformWorldToHClip(o.p);
            o.uv = TRANSFORM_TEX(uv, _BaseMap);
            o.n = TransformObjectToWorldNormal(normal);
            o.tangent = half4(TransformObjectToWorldDir(tangent.xyz), tangent.w * GetOddNegativeScale());
            return o;
        }

        half3 SurfaceNormal(Varyings i)
        {
            half3 n = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, i.uv), _Normal * _BumpScale);
            half3 b = cross(i.n, i.tangent.xyz) * i.tangent.w;
            return SafeNormalize(i.tangent.xyz * n.x + b * n.y + i.n * n.z);
        }

        float4 OutlineVertex(float3 vertex : POSITION, float3 normal : NORMAL) : SV_POSITION
        {
            float4 pos = TransformObjectToHClip(vertex);
            float3 view = TransformWorldToViewDir(TransformObjectToWorldNormal(normal));
            float2 dir = view.xy * rsqrt(max(dot(view.xy, view.xy), .0001));
            float2 offset = dir * float2(_ScreenParams.y / _ScreenParams.x, 1);
            pos.xy += offset * pos.w * (2 * _Width / 1080);
            return pos;
        }
        half4 Outline() : SV_Target { return half4(_Ink.rgb, 1); }
        ENDHLSL

        Pass
        {
            Tags { "LightMode"="UniversalForwardOnly" }
            // ③+⑦의 모델 외곽선만 사용자 스텐실 첫 비트에 표면을 표시한다.
            Stencil
            {
                Ref [_ColorComic]
                WriteMask [_ColorComic]
                Comp Always
                Pass Replace
            }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma shader_feature_local_fragment _ _COLOR_COMIC _DARK_COMIC
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #include "RoomLighting.hlsl"
            #if defined(_COLOR_COMIC)
                #include "Comic/PrintCharacter.hlsl"
            #elif defined(_DARK_COMIC)
                #include "DarkComic/DarkCharacter.hlsl"
            #endif

            half4 Frag(Varyings i) : SV_Target
            {
                float3 diffuse = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb * _BaseColor.rgb;
                float4 metal = SAMPLE_TEXTURE2D(_MetallicGlossMap, sampler_MetallicGlossMap, i.uv);
                float metallic = metal.r * _Metallic;
                float gloss = metal.a * _Smoothness;
                float3 n = SurfaceNormal(i);
                float3 v = GetWorldSpaceNormalizeViewDir(i.p);
                Light key = GetMainLight(TransformWorldToShadowCoord(i.p, false), true, false);
                float shadow = lerp(key.shadowAttenuation, 1, GetMainLightShadowFade(i.p));
                float ao = GetScreenSpaceAmbientOcclusion(GetNormalizedScreenSpaceUV(i.positionCS)).indirectAmbientOcclusion;
                #if defined(_COLOR_COMIC)
                float3 color = PrintCharacter(i.uv, diffuse, n, v, key, shadow, metallic, gloss);
                #elif defined(_DARK_COMIC)
                float3 color = DarkCharacter(i.uv, diffuse, n, v, key, shadow, metallic, gloss);
                #else
                float3 l = key.direction;
                float3 h = SafeNormalize(l + v);
                float light = Beam(i.p, l);
                float exposure = lerp(.54, 1.18, light);
                float ndl = dot(n, l);
                float ndh = saturate(dot(n, h));
                float front = saturate(dot(n, v));
                float fresnel = pow(1 - front, 2.8);
                float side = saturate(ndl * .6 + .5);
                float3 base = diffuse * _Diffuse;
                float3 keyColor = key.color * exposure;
                float3 rim = _Edge.rgb * _Rim * fresnel * side;
                float sheen = .12 + gloss * .74 + metallic * .6;
                float3 color;
                if (_Style < .5)
                {
                    // 천에는 부드러운 반사광을 두고 금속은 원본 맵에 따라 빛을 모은다.
                    float a2 = pow(max(.24, 1 - gloss), 4);
                    float a = ndh * ndh * (a2 - 1) + 1;
                    float3 f0 = lerp(.045, diffuse, metallic);
                    float3 spec = f0 * min(10, a2 / (a * a)) * _Specular;
                    float3 fill = _Fill.rgb * (.7 + .4 * n.y);
                    color = base * fill + _Shadow.rgb;
                    color += (base * (1 - .65 * metallic) + spec) * keyColor * saturate(ndl) * shadow;
                    float3 env = GlossyEnvironmentReflection(reflect(-v, n), saturate(1 - gloss), 1, true);
                    color += env * lerp(f0, 1, fresnel) * sheen * _Specular;
                    color += rim * (1 + gloss);
                }
                else if (_Style < 1.5)
                {
                    // 코트 주름과 가면을 세 덩어리 명암으로 나눈다.
                    float brush = Paint(i.uv * 11) - .5;
                    float tone = side * lerp(.48, 1, shadow) + brush * .14;
                    float low = smoothstep(.22, .33, tone);
                    float high = smoothstep(.61, .71, tone);
                    float3 deep = _Shadow.rgb + base * _Fill.rgb * .67;
                    float3 mid = _Fill.rgb * (base * 1.34 + .018) + base * .24;
                    color = lerp(deep, mid, low);
                    color += high * (base + .02) * keyColor * .77;
                    color += _Specular * _Edge.rgb * sheen * smoothstep(.86, .96, ndh) * shadow;
                    color += rim + _Edge.rgb * _Rim * .18 * smoothstep(.65, .83, tone);
                    color += _Fill.rgb * _Rim * fresnel * (1 - side) * .34;
                    color *= 1 + brush * .27;
                }
                else
                {
                    float shade = side * lerp(.33, 1, shadow);
                    float pale = smoothstep(.13, .44, Luminance(diffuse));
                    float lit = smoothstep(.48, .51, shade + pale * .34);
                    float hatch = Hatch(i.uv * float2(142, 163), saturate(.74 - shade)) * _Hatch;
                    float3 mid = _Shadow.rgb + _Fill.rgb * base * 1.24;
                    color = lerp(mid, keyColor * (base * .95 + _Fill.rgb * .085), lit);
                    color = lerp(color, _Ink.rgb, max(hatch, 1 - smoothstep(.13, .26, front)));
                    float accent = max(smoothstep(.82, .86, ndh) * sheen * _Specular,
                        _Rim * smoothstep(.21, .34, fresnel) * smoothstep(.43, .6, side));
                    color = lerp(color, _Edge.rgb, saturate(accent));
                }
                #endif
                return half4(color * ao + _EmissionColor.rgb, 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "Contour"
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Front ZWrite Off
            HLSLPROGRAM
            #pragma vertex OutlineVertex
            #pragma fragment Outline
            ENDHLSL
        }

        // 코믹스는 불투명 물체를 그린 뒤 게임 카메라에서만 호출한다.
        Pass
        {
            Name "ComicContour"
            Tags { "LightMode"="AWComicContour" }
            Cull Front ZWrite Off
            // 뒷면이 코트 주름이나 가면 안쪽을 검게 덮지 않게 한다.
            Stencil
            {
                Ref [_ColorComic]
                ReadMask [_ColorComic]
                Comp NotEqual
                Pass Keep
            }
            HLSLPROGRAM
            #pragma vertex OutlineVertex
            #pragma fragment Outline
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
            #define ROOM_SKIN 1
            #include "RoomShadow.hlsl"
            ENDHLSL
        }

        Pass
        {
            Tags { "LightMode"="DepthOnly" }
            ColorMask 0
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Depth
            half4 Depth(Varyings i) : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Tags { "LightMode"="DepthNormalsOnly" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Normals
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/PackNormalsTexture.hlsl"
            half4 Normals(Varyings i) : SV_Target
            {
                half3 n = SurfaceNormal(i);
                return half4(PackNormalWSToTexture(n), 0);
            }
            ENDHLSL
        }
    }
}
