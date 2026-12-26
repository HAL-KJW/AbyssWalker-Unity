Shader "AbyssWalker/Dev/Dark Comic Combat"
{
    Properties
    {
        [Enum(Warning,0,Swing,1,Trail,2)] _Mode ("표시 종류", Float) = 0
        [MainColor] _BaseColor ("기본 색", Color) = (1,.15,.1,.5)
        _Ink ("먹선", Color) = (.055,.012,.045,1)
        [HDR] _Edge ("강조색", Color) = (1,.35,.16,1)
        _Width ("선 두께 (1080p)", Range(.5,5)) = 2
        _Fill ("안쪽 농도", Range(0,2)) = 1
        _Gain ("강조 농도", Range(0,6)) = 3
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            ZWrite Off
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 3.5
            #pragma editor_sync_compilation
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor, _Ink, _Edge;
                float _Mode, _Width, _Fill, _Gain;
            CBUFFER_END

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 local : TEXCOORD0;
                float radial : TEXCOORD1;
                half4 color : COLOR;
            };

            Varyings Vert(float3 p : POSITION, float2 uv : TEXCOORD0, half4 tint : COLOR)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(p);
                // 원형 예고는 높이 ±1인 기본 실린더, 직선은 XY 평면 쿼드다.
                bool circle = abs(p.y) > .75;
                o.local = circle ? p.xz : p.xy;
                o.radial = circle ? 1 : 0;
                if (_Mode > .5) o.radial = step(.0001, dot(p.xz, p.xz));
                if (_Mode > 1.5) o.radial = uv.y * 2 - 1;
                o.color = tint;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float width = max(.82, _Width * _ScreenParams.y / 1080);
                if (_Mode < .5)
                {
                    // 원래 예고의 경계 안쪽에만 선을 긋는다. 진해지는 시점은 기존 알파를 따른다.
                    float2 box = (.5 - abs(i.local)) / max(fwidth(i.local), .00001);
                    float radius = length(i.local);
                    float circle = (.5 - radius) / max(fwidth(radius), .00001);
                    float d = (i.radial > .5 ? circle : min(box.x, box.y)) / width;
                    float edge = 1 - smoothstep(1.42, 1.96, d);
                    float lip = smoothstep(.24, .71, d) * (1 - smoothstep(1.13, 1.68, d));
                    float3 color = lerp(_BaseColor.rgb, lerp(_Ink.rgb, _Edge.rgb, lip), edge);
                    float alpha = _BaseColor.a * lerp(_Fill, _Gain, edge);
                    return half4(color, saturate(alpha));
                }
                if (_Mode < 1.5)
                {
                    // 부채꼴의 중심과 끝을 보간해 검의 사거리에 맞춘다.
                    float d = (1 - i.radial) / max(fwidth(i.radial) * width, .0001);
                    float slash = smoothstep(.32, .83, d) * (1 - smoothstep(1.6, 2.14, d));
                    float echo = saturate(1 - abs(d - 3.35) * 2);
                    float rim = 1 - smoothstep(1.85, 2.5, d);
                    float3 color = lerp(_BaseColor.rgb, lerp(_Ink.rgb, _Edge.rgb, slash), rim);
                    float alpha = lerp(_Fill * (.38 + .62 * i.radial), _Gain, max(rim, echo));
                    return half4(color, saturate(alpha * _BaseColor.a));
                }

                // 탄종별 색과 수명은 TrailRenderer의 그라디언트를 그대로 쓴다.
                float v = abs(i.radial);
                float core = 1 - smoothstep(.04, min(.82, .2 + .2 * width), v);
                float3 trail = lerp(i.color.rgb * _Fill, _Ink.rgb, smoothstep(.60, .97, v));
                trail = lerp(trail, _Edge.rgb, core * .52);
                return half4(trail, saturate(i.color.a * _Gain));
            }
            ENDHLSL
        }
    }
}
