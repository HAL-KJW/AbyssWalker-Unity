Shader "AbyssWalker/Boss Rift"
{
    Properties
    {
        [NoScaleOffset] _Flow ("입체 흐름", 3D) = "white" {}
        [HDR] _Ash ("그늘", Color) = (0.017, 0.005, 0.05, 1)
        [HDR] _Mist ("보랏빛 기운", Color) = (0.114, 0.028, 0.33, 1)
        [HDR] _Heart ("균열 안쪽", Color) = (0.36, 0.15, 1.28, 1)
        [HDR] _Vein ("가는 빛줄기", Color) = (0.79, 1.78, 1.84, 1)
        _Glow ("기본 밝기", Range(0,4)) = 0.52
        _Density ("밀도", Range(0.1,12)) = 4.2
        _Speed ("돌 안쪽 흐름", Range(0,2)) = 0.72
        _Curl ("소용돌이", Range(0,1)) = 0.69
        _FuryGlow ("분노 시 추가 밝기", Range(0,3)) = 0.27
        _ArchGlow ("아치 밝기", Range(0,3)) = 1.13
        _Rise ("불길 속도", Range(0,3)) = 1
        _VentGlow ("새어 나오는 빛", Range(0,3)) = 1.82
        _Linger ("남은 연기", Color) = (0.135, 0.088, 0.285, 0.58)
        [HideInInspector] _Plume ("틈새", Float) = 0
        [HideInInspector] _Fade ("소멸", Float) = 0
        [IntRange] _Steps ("깊이 표본 수", Range(6,32)) = 16
        [HideInInspector] _Fury ("분노", Float) = 0
        [HideInInspector] _Arch ("아치", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Cull Back
            ZWrite Off
            Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            TEXTURE3D(_Flow);
            SAMPLER(sampler_Flow);
            CBUFFER_START(UnityPerMaterial)
                half4 _Ash, _Mist, _Heart, _Vein, _Linger;
                float _Glow, _Density, _Speed, _Curl;
                float _FuryGlow, _ArchGlow, _Steps, _Fury, _Arch;
                float _Rise, _VentGlow, _Plume, _Fade;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 local : TEXCOORD1;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);
                o.local = v.positionOS.xyz * 2;
                o.positionWS = TransformObjectToWorld(v.positionOS);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                return o;
            }

            // 돌의 앞면에서 광선을 끊어 반대편 기운이 비치지 않게 한다.
            float StoneDepth(Varyings i, float3 rayWS)
            {
                float raw = SampleSceneDepth(GetNormalizedScreenSpaceUV(i.positionCS));
                if (raw <= 0 || raw >= 1) return 1e5;
                float eye = IsPerspectiveProjection() ? LinearEyeDepth(raw, _ZBufferParams) : LinearDepthToEyeDepth(raw);
                return (eye + TransformWorldToView(i.positionWS).z) / max(0.001, -TransformWorldToViewDir(rayWS).z);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                float3 rayWS = -GetWorldSpaceNormalizeViewDir(i.positionWS);
                // 각 틈의 크기와 방향을 적용한 뒤 광선 길이를 구한다.
                float3 ray = TransformWorldToObjectDir(rayWS, false) * 2;
                float units = length(ray);
                ray /= units;

                // 뼈마다 길이가 다른 타원체 안에서만 적분한다.
                float mid = -dot(i.local, ray);
                float disc = mid * mid + 1 - dot(i.local, i.local);
                clip(disc);
                float extent = sqrt(disc);
                float nearT = mid - extent;
                float farT = min(mid + extent, StoneDepth(i, rayWS) * units);
                clip(farT - nearT);

                float seed = 0;
                #if defined(UNITY_INSTANCING_ENABLED)
                    seed = frac(unity_InstanceID * 0.618034);
                #endif
                float time = _Time.y * _Speed;
                float3 drift = float3(seed + time * .041, seed - time * .23, seed * 2.3);
                drift -= TransformWorldToObjectDir(float3(0, 1, 0)) * (.035 * sin(time * 2.4 + seed * 6));
                // 흐름이 위로 이동하면서 불길 끝을 갈라 놓는다.
                float t = _Time.y * _Rise;
                t += .073 * sin(t * 4.1 + seed * 17);
                float beat = sin(t * 14 + seed * 22) * .09 + sin(t * 22 + seed * 37) * .072;
                float3 wind = float3(seed + .095 * t, seed * 2.7 - .87 * t, seed * 3.9 - .063 * t);
                float dt = (farT - nearT) / _Steps;
                float3 p = i.local + ray * (nearT + dt * .5);
                float4 sum = 0;
                float power = _Glow * (1 + _FuryGlow * _Fury) * lerp(1, _ArchGlow, _Arch);

                power *= lerp(1, _VentGlow, _Plume);
                float cooling = smoothstep(.03, .71, _Fade);
                float sink = smoothstep(.05, .94, _Fade + .09 * seed + _Arch * .085);
                float ash = smoothstep(.12, .55, _Fade) * _Plume;
                float opacity = lerp(1 - sink, 1 - smoothstep(.4, 1, _Fade), _Plume);
                [loop] for (int k = 0; k < (int)_Steps; k++, p += ray * dt)
                {
                    float3 uv = lerp(p * float3(.33, .20, .33) + drift, p * float3(.28, .24, .28) + wind, _Plume);
                    half4 flow = SAMPLE_TEXTURE3D_LOD(_Flow, sampler_Flow, uv, 0) - .5;
                    half4 fine = SAMPLE_TEXTURE3D_LOD(_Flow, sampler_Flow, uv * 2.06 + flow.rgb * .20 - float3(.09, .06, .07) * time, 0) - .5;
                    float field;
                    if (_Plume > 0)
                    {
                        float h = saturate((p.y + .66) * .61);
                        float2 curve = sin(float2(9, 7) * h - float2(14, 11) * t + seed * float2(22, 39));
                        float2 bend = (curve * .69 + flow.xy * 1.45) * h * _Curl;
                        float radius = length(p.xz - bend);
                        float flicker = (.29 + h) * (flow.b * .86 + fine.g * .37);
                        field = .93 - h * 1.10 - radius * 1.20 + flicker + beat + h * curve.x * .11;
                        field -= max(0, -p.y - .65) * 3.6;
                        field -= cooling * (.38 - h * .28);
                        field += ash * (flow.g + .24);
                    }
                    else
                    {
                        float3 q = p;
                        q.xz += (flow.xy + fine.xy * .26) * _Curl * (1 + _Arch * p.y);
                        q.xz += (float2(-p.z,p.x) * flow.a + fine.ba * .23) * _Curl;
                        q.xz *= 1 + _Arch * (.18 + .53 * p.y);
                        field = 1 - length(q) + flow.b * .52 + fine.a * .37 - sink * .72;
                    }
                    float edge = saturate(5 * (1 - dot(p,p)));
                    float smoke = smoothstep(.01, .36, field) * edge;
                    float light = smoothstep(.16, .80, field + fine.b * .65);
                    float strand = 1 - smoothstep(.0, .078, abs(flow.r + fine.g * .49));
                    float alpha = 1 - exp2(-_Density * dt * smoke * (.45 + light));
                    half3 tint = lerp(_Ash.rgb, _Mist.rgb, smoothstep(.06, .51, field));
                    tint = lerp(tint, _Heart.rgb, light * light) + _Vein.rgb * strand * light;
                    tint *= .68 + .6 * smoothstep(-.12, .2, fine.b + flow.a);
                    tint = lerp(tint * power, _Linger.rgb, cooling);
                    alpha *= lerp(1, _Linger.a, ash);
                    sum += (1 - sum.a) * alpha * float4(tint, 1);
                }
                return sum * opacity * lerp(1, saturate(_Fury), _Arch);
            }
            ENDHLSL
        }
    }
}
