// 가면·안감·균열 색을 넓은 명암 위에 남기고 검은 선으로 자세를 나눈다.
half3 PrintCharacter(float2 uv, float3 pigment, float3 n, float3 v, Light key,
    float shadow, float metallic, float gloss)
{
    float ndl = dot(n, key.direction);
    float front = saturate(dot(n, v));
    float light = ndl * .5 + .5 - (1 - shadow) * .42;
    float facing = smoothstep(.38, .46, light);
    float lit = smoothstep(.70, .76, light);
    float value = sqrt(saturate(Luminance(pigment)));
    float bone = smoothstep(.54, .82, value);
    float blue = smoothstep(.13, .45, min(pigment.g, pigment.b) - pigment.r);
    float red = smoothstep(.09, .47, pigment.r - max(pigment.g, pigment.b));

    float3 base = _Diffuse * pigment;
    float3 deep = _Shadow.rgb + base * _Fill.rgb * .31;
    float3 mid = base * (.41 + .68 * _Fill.rgb) + _Fill.rgb * .019;
    float3 face = (base * .93 + _Edge.rgb * .012) * key.color;
    float3 color = lerp(lerp(deep, mid, facing), face, lit);
    color = max(color, base * (bone * .52 + red * .79 + blue * 1.28));

    // 선의 간격은 UV에 고정하고, 화면보다 가는 빗금은 부드럽게 지운다.
    float hatch = Hatch(uv * float2(72, 91), saturate(.88 - light)) * _Hatch;
    float silhouette = 1 - smoothstep(.12, .26, front);
    color = lerp(color, _Ink.rgb, max(hatch, silhouette) * (1 - blue));

    float sheen = saturate(.15 + metallic * .83 + gloss * .52);
    float ndh = saturate(dot(n, SafeNormalize(v + key.direction)));
    float cut = smoothstep(.90, .95, ndh) * sheen * shadow * _Specular;
    float rim = (1 - smoothstep(.24, .385, front)) * smoothstep(.52, .67, light);
    float3 trim = lerp(_Fill.rgb, _Edge.rgb, smoothstep(.45, .61, light));
    float edge = saturate((rim * _Rim + cut) * (1 - blue));
    return lerp(color, trim * (1 + metallic * .4), edge);
}
