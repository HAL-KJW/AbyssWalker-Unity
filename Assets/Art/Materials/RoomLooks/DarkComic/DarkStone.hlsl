// ③과 같은 방향으로 긋되 카메라가 움직여도 빗금은 돌에 붙어 있다.
half3 DarkStone(float2 uv, float3 p, float3 n, float3 surface)
{
    float value = sqrt(saturate(Luminance(surface)));
    float2 press = (p.xz + p.y * float2(.47, .73)) / _Scale;
    float phase = dot(press, float2(.1175, 1.0895)) * 12;
    float shade = 1 - smoothstep(.12, .54, value);
    float ink = 0;
    float3 color = surface;

    if (_IsCourt > .5)
    {
        float4 slab = SAMPLE_TEXTURE2D(_SurfaceMap, sampler_SurfaceMap, uv);
        ink = 1 - smoothstep(.19, .62, slab.b);
        float nick = smoothstep(.09, .25, dot(slab.rg - .5, float2(.58,.42)));
        color += _Highlight.rgb * nick * (.016 + .046 * value);
    }
    else
    {
        color *= _Architecture;
        shade *= .56;
        if (_Facet > .5)
        {
            // 석함의 윗면과 옆면도 회보라 계열로 묶고 원래 뚜껑 무늬를 살린다.
            float lid = smoothstep(.6, .91, n.y);
            float3 tone = lerp(_Ambient.rgb, _Mineral.rgb, lid);
            color = tone * (.27 + 1.1 * value) + surface * .25;
            color *= lerp(_FacetAmbient, 1, saturate(dot(n, GetMainLight().direction)));
        }
    }

    // 원근에 따라 한 픽셀보다 가늘어지는 선은 서서히 지운다.
    float pixel = max(.001, fwidth(phase));
    float stroke = 1 - smoothstep(shade * .18, shade * .18 + pixel, abs(frac(phase) - .5));
    float hatch = stroke * shade * _Pattern * (1 - smoothstep(.23, .55, pixel));
    color = lerp(color, _Ink.rgb, saturate(ink * _Detail + hatch * (1.83 - hatch * .83)));
    if (_ShadowStrength > 0)
    {
        float visibility = GetMainLight(TransformWorldToShadowCoord(p, false), true, false).shadowAttenuation;
        color *= lerp(1, visibility, _ShadowStrength * (1 - GetMainLightShadowFade(p)));
    }
    return color;
}
