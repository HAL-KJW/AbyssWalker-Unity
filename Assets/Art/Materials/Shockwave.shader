Shader "AbyssWalker/Shockwave"
{
    Properties
    {
        [HDR] _Core ("중심광", Color) = (2.5, 1.5, 0.55, 1)
        [HDR] _Edge ("가장자리", Color) = (1.8, 0.09, 0.01, 1)
        _Trail ("잔광 길이", Range(0.01, 2)) = 0.65
        [PerRendererData] _Radius ("바깥 반경", Float) = 0
        [PerRendererData] _Width ("고리 두께", Float) = 0.32
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Core, _Edge;
                float _Trail, _Radius, _Width;
            CBUFFER_END

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 offset : TEXCOORD0;
            };

            Varyings Vert(float3 positionOS : POSITION)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(positionOS);
                output.offset = mul((float3x3)GetObjectToWorldMatrix(), positionOS).xz;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float depth = _Radius - length(input.offset);
                float aa = max(fwidth(depth), 0.001);
                float band = abs(depth - _Width * 0.5);
                float core = 1 - smoothstep(0, _Width * 0.5, band);
                float ring = 1 - smoothstep(_Width * 0.5 - aa, _Width * 0.5 + aa, band);
                float glow = 1 - smoothstep(0, _Trail, max(depth - _Width, -depth * 3));
                half4 color = lerp(_Edge, _Core, core);
                color.a *= max(ring, glow * glow * 0.55);
                return color;
            }
            ENDHLSL
        }
    }
}
