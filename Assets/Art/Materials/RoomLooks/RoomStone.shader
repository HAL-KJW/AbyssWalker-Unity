Shader "AbyssWalker/Dev/Room Stone"
{
    Properties
    {
        [Toggle(_DARK_COMIC)] _DarkComic ("순수 ③ 먹선", Float) = 0
        [Toggle(_COLOR_COMIC)] _ColorComic ("③+⑦ 채색", Float) = 0
        [Enum(Real,0,Paint,1,Ink,2)] _Style ("표현 방식", Float) = 0
        [NoScaleOffset] _SurfaceMap ("판석 기울기 RG · 모서리 B · 색 변화 A", 2D) = "gray" {}
        _Ambient ("그늘", Color) = (0.19,0.21,0.3,1)
        _Mineral ("돌의 기본색", Color) = (0.46,0.47,0.52,1)
        _Vein ("돌의 보조색", Color) = (0.25,0.27,0.41,1)
        _Ink ("틈과 먹선", Color) = (0.04,0.03,0.06,1)
        _Highlight ("마모된 가장자리", Color) = (1,0.84,0.63,1)
        _Relief ("돌의 요철", Range(0,2)) = 1
        _Detail ("원본 결", Range(0,2)) = 1
        _Roughness ("거칠기", Range(0.24,0.95)) = 0.52
        _Gloss ("반사 강도", Range(0,2)) = 0.7
        _Bounce ("그늘의 반사광", Range(0,1)) = 0.2
        _Sun ("주광 세기", Range(0,2)) = 1
        _Architecture ("기둥과 문 반사광", Range(0,2)) = 1
        _Pattern ("붓결과 빗금", Range(0,1)) = 0.7
        _Scale ("결 크기", Range(0.3,3)) = 1
        [HideInInspector][MainTexture] _BaseMap ("표면", 2D) = "white" {}
        [HideInInspector] _BaseColor ("원래 색", Color) = (1,1,1,1)
        [HideInInspector] _IsCourt ("바닥", Float) = 0
        [HideInInspector] _Cull ("뒷면", Float) = 2
        [HideInInspector] _BandAxis ("빛 방향", Vector) = (0,0,1,0)
        [HideInInspector] _Bands ("빛 위치와 폭", Vector) = (-10,0,10,2)
        [HideInInspector] _GroundY ("바닥 높이", Float) = 0
        [HideInInspector] _Fade ("가림 완화", Float) = 0
        [HideInInspector] _Feather ("가림 경계", Float) = 0.6
        [HideInInspector] _ShadowStrength ("원본 그림자 농도", Float) = 0
        [HideInInspector] _Facet ("석함 면 명암", Float) = 0
        [HideInInspector] _FacetAmbient ("석함 그늘", Float) = 0
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Cull [_Cull]

        HLSLINCLUDE
        #pragma editor_sync_compilation
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);
        TEXTURE2D(_SurfaceMap);
        SAMPLER(sampler_SurfaceMap);
        float4 _RoomFocus;

        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST, _BaseColor;
            float4 _Ambient, _Mineral, _Vein, _Ink, _Highlight;
            float4 _BandAxis, _Bands;
            float _GroundY, _Style, _IsCourt, _Fade, _Feather;
            float _DarkComic, _ColorComic, _ShadowStrength, _Facet, _FacetAmbient;
            float _Relief, _Detail, _Roughness, _Gloss, _Bounce, _Sun, _Architecture, _Pattern, _Scale;
        CBUFFER_END

        struct Varyings
        {
            float4 positionCS : SV_POSITION;
            float3 p : TEXCOORD0;
            float2 uv : TEXCOORD1;
        };

        Varyings Vert(float3 vertex : POSITION, float2 uv : TEXCOORD0)
        {
            Varyings o;
            o.p = TransformObjectToWorld(vertex);
            o.positionCS = TransformWorldToHClip(o.p);
            o.uv = TRANSFORM_TEX(uv, _BaseMap);
            return o;
        }

        float3 Face(Varyings i)
        {
            float3 n = SafeNormalize(cross(ddx(i.p), ddy(i.p)));
            return faceforward(n, -GetWorldSpaceViewDir(i.p), n);
        }

        // 기존 RoomOcclusion과 같은 범위에서만 앞쪽 기둥을 비운다.
        void ClipObstacle(Varyings i)
        {
            if (_Fade < .5 || _RoomFocus.w <= 0) return;
            float3 ray = _RoomFocus.xyz - GetCameraPositionWS();
            float3 offset = i.p - GetCameraPositionWS();
            float t = dot(offset, ray) / max(dot(ray, ray), .0001);
            if (t > 0 && t < 1)
            {
                float r = length(offset - t * ray) / t;
                float opacity = smoothstep(_RoomFocus.w, _RoomFocus.w + _Feather, r);
                clip(opacity - InterleavedGradientNoise(i.positionCS.xy, 0));
            }
        }
        ENDHLSL

        Pass
        {
            Tags { "LightMode"="UniversalForwardOnly" }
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
                #include "Comic/PrintStone.hlsl"
            #elif defined(_DARK_COMIC)
                #include "DarkComic/DarkStone.hlsl"
            #endif

            half4 Frag(Varyings i) : SV_Target
            {
                float3 n = Face(i);
                ClipObstacle(i);
                float3 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb * _BaseColor.rgb;
                #if defined(_COLOR_COMIC)
                return half4(PrintStone(i.uv, i.p, n, albedo), 1);
                #elif defined(_DARK_COMIC)
                return half4(DarkStone(i.uv, i.p, n, albedo), 1);
                #else
                float3 v = GetWorldSpaceNormalizeViewDir(i.p);
                float grain = sqrt(max(albedo.g, 0));
                float2 plane = i.p.xz + i.p.y * float2(.32, .68);
                float tile = .5, bevel = 1, ao = 1;
                float material;
                if (_IsCourt > .5)
                {
                    // 40m 판석의 넓은 명암을 걷어 내고 결, 틈, 접촉 그늘을 살린다.
                    float4 mask = SAMPLE_TEXTURE2D(_SurfaceMap, sampler_SurfaceMap, i.uv);
                    float mean = sqrt(max(.001, SAMPLE_TEXTURE2D_LOD(_BaseMap, sampler_BaseMap, i.uv, 6).g));
                    material = clamp(grain / mean, .36, 1.63);
                    ao = lerp(.22, 1, smoothstep(.04, .245, mean));
                    tile = mask.a;
                    bevel = mask.b;
                    float2 slope = (mask.rg - 128.0 / 255) * 1.5 * _Relief;
                    n = normalize(float3(slope.x, 1, slope.y));
                }
                else
                {
                    material = clamp(grain * 2.85, .19, 1.92);
                    tile = Field(plane * .66);
                    ao = lerp(.4, 1, smoothstep(.017, .18, grain));
                }

                Light key = GetMainLight(TransformWorldToShadowCoord(i.p, false), true, false);
                float3 l = key.direction;
                float shadow = lerp(key.shadowAttenuation, 1, GetMainLightShadowFade(i.p));
                float sky = GetScreenSpaceAmbientOcclusion(GetNormalizedScreenSpaceUV(i.positionCS)).indirectAmbientOcclusion;
                float light = Beam(i.p, l);
                float ndl = saturate(dot(n, l));
                float3 h = SafeNormalize(l + v);
                float ndh = saturate(dot(n, h));
                float2 p = plane / _Scale;
                float3 stone = lerp(_Vein.rgb, _Mineral.rgb, tile);
                float incident = _Sun * ndl * lerp(_Bounce, 1, light) * shadow;
                float3 ambient = _Ambient.rgb * (.72 + .43 * tile);
                float3 color;

                if (_Style < .5)
                {
                    // 마모에 따른 거칠기 차이로 시선 방향에 따라 반사가 달라진다.
                    float mottling = Field(p * 1.4);
                    float rough = clamp(_Roughness + (mottling - .5) * .32 + (tile - .5) * .16, .24, .94);
                    float a2 = pow(rough, 4);
                    float den = ndh * ndh * (a2 - 1) + 1;
                    float spec = min(5, a2 / (den * den)) * .047;
                    float fresnel = pow(1 - saturate(dot(n, v)), 4);
                    float3 glint = _Highlight.rgb * _Gloss * (spec + fresnel * .25);
                    color = ambient + (stone + glint) * incident * key.color;
                    float3 skyReflection = GlossyEnvironmentReflection(reflect(-v, n), rough, 1, true);
                    color += skyReflection * _Gloss * (.026 + fresnel * .36) * (1 - rough) * bevel;
                    color *= max(.14, 1 + (material - 1) * _Detail);
                    color *= lerp(.16, 1, bevel);
                }
                else if (_Style < 1.5)
                {
                    float2 brushUV = p * float2(1, .86) + tile * _IsCourt * float2(8.5, 4.2);
                    float paint = Paint(brushUV) - .5;
                    if (_IsCourt < .5) paint *= .44;
                    float drag = _Pattern * (paint + (material - 1) * .24);
                    float block = smoothstep(.17, .84, light + drag * .72);
                    float wash = Field(p * float2(.27, .42)) - .5;
                    float3 under = lerp(_Vein.rgb, _Ambient.rgb, saturate(.63 * tile + .18 + wash + drag));
                    float3 top = lerp(stone, _Highlight.rgb, block * .65);
                    color = under * (.69 + .41 * tile);
                    color += key.color * top * incident * max(.18, 1 + drag * 1.38);
                    color += _Highlight.rgb * _Gloss * smoothstep(.83, .98, ndh + drag * .16)
                        * shadow * (.08 + light * .31);
                    color *= max(.12, 1 + (material - 1) * _Detail + drag * .69);
                    color = lerp(_Ink.rgb, color, smoothstep(.02, .88, bevel));
                }
                else
                {
                    float scratch = Field(p * 6.5);
                    float grey = light + (material - 1) * .4 + (scratch - .5) * .1;
                    float tone = grey + (tile - .5) * .17;
                    float lit = .27 * smoothstep(.25, .34, tone) + .34 * smoothstep(.5, .62, tone)
                        + .39 * smoothstep(.76, .87, tone);
                    float cut = smoothstep(.48, .6, shadow) * smoothstep(.06, .24, ndl);
                    float3 mid = ambient + stone * lerp(.18, .42, tile);
                    color = lerp(mid, _Highlight.rgb * key.color * _Sun, lit * cut * .37);
                    color += _Highlight.rgb * _Gloss * smoothstep(.83, .89, grey) * cut * .35;
                    float shade = 1 - saturate(grey * .81 + cut * .32);
                    float hatch = Hatch(p * float2(13, 17) + tile * _IsCourt, shade * (.83 + .27 * scratch));
                    float black = max(1 - smoothstep(.38, .75, bevel), 1 - smoothstep(.28, .58, material));
                    black = max(black, _Pattern * hatch);
                    black = max(black, .78 * (1 - cut));
                    color *= max(.08, 1 + (material - 1) * _Detail + (scratch - .5) * .22);
                    color = lerp(color, _Ink.rgb, black);
                }
                // 기둥에 남은 밝은 마모와 계단 윗면에만 따뜻한 반사광을 더한다.
                if (_IsCourt < .5)
                {
                    float faceUp = saturate(n.y);
                    float bounce = saturate(grain) * saturate(grain) * (.21 + .81 * faceUp);
                    if (_Style > 1.5)
                        bounce *= .26 + .74 * smoothstep(.35, .46, grain);
                    color += _Architecture * (_Highlight.rgb * bounce + _Ambient.rgb * grain * .24);
                }
                return half4(color * ao * sky, 1);
                #endif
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
            half4 Depth(Varyings i) : SV_Target { ClipObstacle(i); return 0; }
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
                float3 n = Face(i);
                ClipObstacle(i);
                return half4(PackNormalWSToTexture(n), 0);
            }
            ENDHLSL
        }
    }
}
