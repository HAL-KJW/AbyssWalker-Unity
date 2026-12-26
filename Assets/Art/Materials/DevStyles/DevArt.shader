Shader "AbyssWalker/Dev/Art Preview"
{
    Properties
    {
        _Strength ("적용 강도", Range(0,1)) = 1
        _Contrast ("명암 대비", Range(0.4,2)) = 1
        _Lift ("밝기", Range(-0.3,0.3)) = 0
        _Chroma ("원색 채도", Range(0,2)) = 1
        _Palette ("색조 강도", Range(0,1)) = 0
        _Dark ("어두운 면", Color) = (0.04,0.05,0.1,1)
        _Mid ("중간 면", Color) = (0.35,0.41,0.58,1)
        _Light ("밝은 면", Color) = (1,0.83,0.63,1)
        _Tint ("보조 색채", Color) = (0.1,0.4,0.6,1)
        _Wash ("색채 번짐", Range(0,1)) = 0
        _Steps ("명암 단계 수", Range(2,12)) = 5
        _Cel ("명암 단순화", Range(0,1)) = 0
        _Ink ("먹색", Color) = (0.03,0.03,0.06,1)
        _Width ("윤곽 너비", Range(1,4)) = 1
        _Outline ("실루엣 농도", Range(0,1)) = 0
        _Rim ("가장자리 빛", Range(0,1)) = 0
        _Relief ("입체 부분 명암", Range(-0.25,0.25)) = 0
        _Interior ("내부 선 농도", Range(0,1)) = 0
        _Hatch ("그늘 빗금", Range(0,1)) = 0
        _Stroke ("붓결", Range(0,1)) = 0
        _Grain ("종이 결", Range(0,1)) = 0
        _Scale ("표면 무늬 크기", Range(0.4,3)) = 1
        _Smooth ("표면 정리", Range(0,1)) = 0
        _Accent ("공격색 보존", Range(0,1)) = 1
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            ZTest Always ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.5

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            TEXTURE2D_X_FLOAT(_StyleDepth);

            CBUFFER_START(UnityPerMaterial)
                float4 _Dark, _Mid, _Light, _Tint, _Ink;
                float _Strength, _Contrast, _Lift, _Chroma, _Palette;
                float _Wash, _Steps, _Cel, _Width, _Outline, _Rim, _Relief, _Interior;
                float _Hatch, _Stroke, _Grain, _Scale, _Smooth, _Accent;
            CBUFFER_END

            float Luma(float3 color)
            {
                return dot(color, float3(0.2126, 0.7152, 0.0722));
            }

            float4 Scene(float2 uv)
            {
                return SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_LinearClamp, uv, 0);
            }

            float SampleStyleDepth(float2 uv)
            {
                return SAMPLE_TEXTURE2D_X_LOD(_StyleDepth, sampler_PointClamp, uv, 0).r;
            }

            float Depth(float2 uv)
            {
                return LinearEyeDepth(SampleStyleDepth(uv), _ZBufferParams);
            }

            // 시간 값 없이 같은 표면에는 같은 무늬가 놓이게 한다.
            float Hash(float2 p)
            {
                float3 n = frac(p.xyx * float3(0.1031,0.1030,0.0973));
                n += dot(n, n.yzx + 33.33);
                return frac((n.x + n.y) * n.z);
            }

            float Noise(float2 uv)
            {
                float2 cell = floor(uv);
                float2 t = smoothstep(0, 1, frac(uv));
                float a = lerp(Hash(cell), Hash(cell + float2(1,0)), t.x);
                float b = lerp(Hash(cell + float2(0,1)), Hash(cell + 1), t.x);
                return lerp(a, b, t.y);
            }

            // 깊이에서 바닥과 기둥의 위치를 복원한다.
            float3 World(float2 uv, float depth)
            {
                #if !UNITY_REVERSED_Z
                    depth = lerp(UNITY_NEAR_CLIP_VALUE, 1, depth);
                #endif
                return ComputeWorldSpacePosition(uv, depth, UNITY_MATRIX_I_VP);
            }

            float Paint(float2 p)
            {
                // 넓은 색면 안에 방향이 조금씩 다른 붓 자국을 겹친다.
                float broad = Noise(p * float2(2.2, 3.6));
                p.y += broad * 0.08;
                float brush = Noise(p * float2(4.2, 21));
                float2 cross = mul(float2x2(0.62, 0.78, -0.78, 0.62), p);
                float ridge = Noise(cross * float2(5, 25));
                float strokes = lerp(brush, ridge, smoothstep(0.33, 0.71, broad));
                return (broad - 0.5) * 0.14 + (strokes - 0.5) * 0.23;
            }

            float Hatch(float2 p, float value)
            {
                // 멀어질수록 빗금을 흐려 떨림을 줄인다.
                float phase = (p.y + p.x * 0.45) * 12;
                float pixel = fwidth(phase);
                float shade = 1 - smoothstep(0.12, 0.54, value);
                float distanceToLine = abs(frac(phase) - 0.5);
                float weight = shade * 0.18;
                return shade * (1 - smoothstep(weight, weight + max(pixel, 0.001), distanceToLine))
                    * (1 - smoothstep(0.23, 0.55, pixel));
            }

            // 재질의 세 색 사이를 잇고 가장 밝은 부분은 흰색으로 남긴다.
            float3 Tone(float value, float wash)
            {
                float3 mid = lerp(_Mid.rgb, _Tint.rgb, wash);
                float3 ramp = lerp(LinearToSRGB(_Dark.rgb), LinearToSRGB(mid), saturate(value / 0.38));
                ramp = lerp(ramp, LinearToSRGB(_Light.rgb), saturate((value - 0.38) / 0.31));
                return lerp(ramp, 1, saturate((value - 0.69) / 0.31));
            }

            float4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv = input.texcoord;
                float4 source = Scene(uv);
                float3 original = LinearToSRGB(saturate(source.rgb));
                float2 stepUV = _BlitTexture_TexelSize.xy * max(1, _Width * _ScreenSize.y / 1080);
                float2 dx = float2(stepUV.x, 0), dy = float2(0, stepUV.y);

                float raw = SampleStyleDepth(uv);
                float z = LinearEyeDepth(raw, _ZBufferParams);
                float4 around = float4(Depth(uv - dx), Depth(uv + dx), Depth(uv - dy), Depth(uv + dy));
                float nearest = min(min(around.x, around.y), min(around.z, around.w));
                // 먼 쪽에만 선을 그려 가느다란 팔다리를 지킨다.
                float contour = smoothstep(0.004, 0.014, (z - nearest) / z);
                float rim = smoothstep(0.008, 0.034, (max(around.x, around.z) - z) / z);
                float3 world = World(uv, raw);
                float2 plane = world.xz + world.y * float2(0.47, 0.73);
                float2 p = mul(float2x2(0.95, 0.31, -0.31, 0.95), plane) / _Scale;
                // 바닥의 얼룩은 정리하고 입체적인 부분의 명암은 살린다.
                float flatness = 1 - smoothstep(0.001, 0.009, fwidth(world.y));
                float detail = 1 - smoothstep(0.09, 0.24, max(length(ddx(p)), length(ddy(p))));
                float marks = detail * lerp(0.24, 1, flatness);

                float3 l = Scene(uv - dx).rgb;
                float3 r = Scene(uv + dx).rgb;
                float3 u = Scene(uv - dy).rgb;
                float3 d = Scene(uv + dy).rgb;
                float4 values = sqrt(saturate(float4(Luma(l), Luma(r), Luma(u), Luma(d))));
                float edge = length(values.xz - values.yw);
                float inner = smoothstep(0.075, 0.21, edge);
                float3 blur = (l + r + u + d + 2 * source.rgb) / 6;
                if (_Smooth > 0)
                {
                    float2 a = (dx + dy) * 2;
                    float2 b = (dx - dy) * 2;
                    float3 broad = (Scene(uv + a).rgb + Scene(uv - a).rgb
                        + Scene(uv + b).rgb + Scene(uv - b).rgb) * 0.25;
                    blur = lerp(blur, broad, flatness * 0.53);
                }
                float3 base = lerp(original, LinearToSRGB(saturate(blur)), _Smooth * (1 - inner));

                float y = Luma(base);
                float light = (y - 0.35) * _Contrast + 0.35 + _Lift;
                light = lerp(light, y + _Lift + _Relief, (1 - flatness) * 0.65);
                if (_Stroke > 0) light += _Stroke * Paint(p) * marks;
                light = saturate(light);
                float bands = light * round(_Steps);
                float celValue = (floor(bands) + smoothstep(0.35, 0.65, frac(bands))) / round(_Steps);
                light = lerp(light, celValue, _Cel);

                float wash = 0;
                if (_Wash > 0) wash = smoothstep(0.26, 0.79, Noise(p * 0.52)) * _Wash * marks;
                float3 color = lerp(light.xxx, Tone(light, wash), _Palette);
                color += (base - y) * _Chroma;
                float lines = max(_Outline * contour, _Interior * inner * (1 - light));
                if (_Hatch > 0) lines = max(lines, _Hatch * Hatch(p, light) * sqrt(marks));
                color = lerp(color, LinearToSRGB(_Ink.rgb), lines);
                color = lerp(color, LinearToSRGB(_Light.rgb), _Rim * rim * (1 - contour));
                color += _Grain * (Hash(input.positionCS.xy) - 0.5) * 0.12;

                // 공격 예고, 탄환, 광원은 고유색을 유지한다.
                float peak = max(original.r, max(original.g, original.b));
                float chroma = peak - min(original.r, min(original.g, original.b));
                float accent = max(smoothstep(0.17, 0.40, chroma), smoothstep(0.78, 0.97, peak));
                accent = max(accent, smoothstep(0.09, 0.23, original.r - max(original.g, original.b)));
                float3 result = SRGBToLinear(saturate(color));
                float weight = _Strength * (1 - accent * _Accent);
                return float4(lerp(source.rgb, result, weight), source.a);
            }
            ENDHLSL
        }
    }
}
