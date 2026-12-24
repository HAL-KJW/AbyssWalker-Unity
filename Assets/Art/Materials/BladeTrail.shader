Shader "AbyssWalker/BladeTrail"
{
    Properties
    {
        _Glow ("빛 세기", Range(0, 5)) = 1.6
        _Core ("날 두께", Range(0.01, 0.25)) = 0.095
        _Veil ("안쪽 농도", Range(0, 1)) = 0.42
        [HideInInspector] _EchoTint ("잔상", Color) = (0,0,0,0)
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+10" "RenderType"="Transparent" }
        Pass
        {
            Cull Off
            ZWrite Off
            Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _Glow, _Core, _Veil;
                float4 _EchoTint;
            CBUFFER_END

            struct Input { float4 position : POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; float3 normal : NORMAL; };
            struct Varyings { float4 position : SV_POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; float rim : TEXCOORD1; };
            Varyings Vert(Input input)
            {
                Varyings o;
                o.position = TransformObjectToHClip(input.position.xyz);
                o.uv = input.uv;
                o.color = input.color;
                o.rim = 0;
                if (_EchoTint.a > 0)
                {
                    float3 view = GetWorldSpaceNormalizeViewDir(TransformObjectToWorld(input.position.xyz));
                    o.rim = 1 - saturate(abs(dot(view, TransformObjectToWorldNormal(input.normal))));
                }
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                if (_EchoTint.a > 0)
                {
                    float rim = i.rim * i.rim;
                    float alpha = _EchoTint.a * (0.32 + 0.68 * rim);
                    // 겹친 자세도 구분되도록 가장자리만 밝게 띄운다.
                    half3 echo = lerp(_EchoTint.rgb, 1.0h, rim * rim);
                    return half4(echo * alpha * (0.68 + 1.3 * rim), alpha);
                }
                float age = saturate(i.uv.x);
                float across = i.uv.y;
                half3 tint = i.color.rgb;
                if (across > 3.5)
                {
                    float band = saturate(1 - abs(across - 4.5) * 2);
                    float glow = band * (1 - age) * i.color.a;
                    return half4((tint + pow(band, 5)) * glow * _Glow, glow * 0.64);
                }
                if (across > 1.5)
                {
                    float spark = saturate(1 - abs(across - 2.5) * 2);
                    float opacity = i.color.a * (1 - age * age);
                    return half4((tint + spark * spark) * _Glow * opacity, opacity);
                }

                // 바깥쪽 백색 칼날과 안쪽의 가느다란 두 겹을 시간차로 지운다.
                float rim = 0.82 + age * 0.08;
                float dist = abs(across - rim);
                float core = 1 - smoothstep(0, _Core * (1.1 - 0.8 * age), dist);
                float edge = exp2(-dist * 15);
                float glint = 1 - smoothstep(0, 0.028, abs(across - 0.965 + age * 0.03));
                float wisp = 1 - smoothstep(0, 0.034, abs(across - 0.51 - 0.22 * age * age));
                float body = smoothstep(0, rim, across) * (1 - smoothstep(rim, 1, across));
                float ink = body * _Veil * (1 - age);
                float fade = i.color.a * (1 - smoothstep(0.08, 1, age));
                float light = edge + glint * 0.60 + wisp * 0.52;
                half3 rgb = tint * (ink + light * _Glow) + core * _Glow;
                return half4(rgb * fade, saturate(ink + light + core) * fade);
            }
            ENDHLSL
        }
    }
}
