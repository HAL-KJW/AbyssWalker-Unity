// 가면과 어깨의 밝은 면, 코트의 접힌 면을 세 명암으로 나눈다.
half3 DarkCharacter(float2 uv, float3 pigment, float3 n, float3 v, Light key,
    float shadow, float metallic, float gloss)
{
    float front = saturate(dot(n, v));
    float facing = saturate(dot(n, key.direction) * .51 + .51 - (1 - shadow) * .38);
    float middle = smoothstep(.31, .40, facing);
    float exposed = smoothstep(.7, .78, facing);
    float paper = smoothstep(.48, .79, sqrt(saturate(Luminance(pigment))));
    float lining = smoothstep(.07, .35, pigment.r - max(pigment.g, pigment.b));

    float3 base = pigment * _Diffuse;
    float3 shadowTone = _Shadow.rgb + base * _Fill.rgb * .42;
    float3 middleTone = base * (.56 + _Fill.rgb * .5) + _Fill.rgb * .033;
    float3 lightTone = (base * .85 + _Edge.rgb * .016) * key.color;
    float3 color = lerp(lerp(shadowTone, middleTone, middle), lightTone, exposed);
    float strokes = Hatch(uv * float2(65, 84), saturate(.84 - facing)) * _Hatch;
    color = lerp(color, _Ink.rgb, strokes);
    color = max(color, base * (paper * .69 + lining * .79));

    // 어두운 바닥에서도 검은 외곽선 안쪽으로 얇은 아이보리 선을 남긴다.
    float gleam = saturate(dot(n, SafeNormalize(key.direction + v)));
    float cut = smoothstep(.905, .969, gleam) * (.09 + .57 * metallic + .36 * gloss);
    float rim = (1 - smoothstep(.15, .25 + .135 * _Rim, front)) * (.33 + .48 * facing);
    float weight = saturate(rim * _Rim + cut * shadow * _Specular);
    return lerp(color, _Edge.rgb, weight);
}
