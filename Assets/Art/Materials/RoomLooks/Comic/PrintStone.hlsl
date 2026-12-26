// 판석의 색과 기둥 밑 그늘은 전용 UV에 구워져 있다. 빛줄기는 덧그리지 않는다.
half3 PrintStone(float2 uv, float3 p, float3 n, float3 pigment)
{
    float3 color = pigment;
    float2 paper = (p.xz + p.y * float2(.45, .82)) / _Scale;
    float value = sqrt(saturate(Luminance(pigment)));
    float turn = .5;
    float pen = 0;
    float margin = 0;
    if (_IsCourt > .5)
    {
        float4 cell = SAMPLE_TEXTURE2D(_SurfaceMap, sampler_SurfaceMap, uv);
        turn = cell.a;
        pen = 1 - smoothstep(.38, .69, cell.b);
        // 굵은 밉에서 판석 가장자리를 읽어 중앙의 빗금을 걷어 낸다.
        float shoulder = SAMPLE_TEXTURE2D_LOD(_SurfaceMap, sampler_SurfaceMap, uv, 3.5).b;
        margin = 1 - smoothstep(.69, .97, shoulder);
    }
    else
    {
        // 돌의 앞면과 윗면을 구분한다. 석함만 원래의 면 조명을 받는다.
        color *= _Architecture;
        if (_Facet > .5)
        {
            float lid = smoothstep(.63, .89, n.y);
            float3 patina = lerp(_Ambient.rgb, _Highlight.rgb, lid);
            color = color * patina + _Ambient.rgb * .087;
            color *= lerp(_FacetAmbient, 1, saturate(dot(n, GetMainLight().direction)));
        }
        float boundary = fwidth(value);
        margin = smoothstep(.035, .21, boundary);
        pen = smoothstep(.068, .29, boundary) * (1 - smoothstep(.10, .43, value));
    }

    // 월드 좌표를 써서 카메라가 움직여도 빗금이 돌 위에 남는다.
    float fiber = Field(paper * float2(3.8, 6.6) + turn);
    float dim = 1 - smoothstep(.095, .48, value);
    float drag = smoothstep(.42, .88, fiber + dim * .11);
    float shade = dim * (.065 + .42 * drag + .44 * margin);
    float2 inkUV = paper * float2(13.4, 16.1) + turn * 3.65 + fiber * .13;
    float hatch = Hatch(inkUV, shade);
    color = lerp(color, _Ink.rgb, saturate(pen * _Detail + hatch * _Pattern * (.46 + .54 * max(margin, drag))));

    if (_ShadowStrength > 0)
    {
        float raw = GetMainLight(TransformWorldToShadowCoord(p, false), true, false).shadowAttenuation;
        float shadow = lerp(raw, 1, GetMainLightShadowFade(p));
        color *= lerp(1, shadow, _ShadowStrength);
    }
    return color;
}
