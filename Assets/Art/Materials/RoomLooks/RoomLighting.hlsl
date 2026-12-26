#ifndef ABYSS_DEV_ROOM_LIGHTING
#define ABYSS_DEV_ROOM_LIGHTING
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

float Grain(float2 cell)
{
    float3 p = frac(cell.xyx * float3(.1031, .1030, .0973));
    p += dot(p, p.yzx + 33.33);
    return frac((p.x + p.y) * p.z);
}

float Field(float2 uv)
{
    float2 i = floor(uv);
    float2 f = smoothstep(0, 1, frac(uv));
    float a = lerp(Grain(i), Grain(i + float2(1, 0)), f.x);
    float b = lerp(Grain(i + float2(0, 1)), Grain(i + 1), f.x);
    return lerp(a, b, f.y);
}

// 광선이 바닥과 만나는 점을 기준으로 빛의 폭과 방향을 공유한다.
float Beam(float3 position, float3 lightDir)
{
    float3 ground = position - lightDir * ((position.y - _GroundY) / max(.08, lightDir.y));
    float x = dot(_BandAxis, float4(ground, 1));
    float scatter = Field(ground.xz * .64) - .5;
    float3 d = abs(x + scatter * .38 - _Bands.xyz) / _Bands.w;
    float u = min(d.y, min(d.x * 1.16, d.z));
    float ray = exp2(-u * u * 1.4);
    float split = 1 - smoothstep(.03, .24, abs(u - 1.28));
    return saturate(ray * (1 + scatter * .26) + .22 * split);
}

float LineWeight(float phase, float density)
{
    float pixel = max(.001, fwidth(phase));
    float d = abs(frac(phase) - .5);
    float lineWidth = saturate(density) * .39;
    return (1 - smoothstep(lineWidth - pixel * .5, lineWidth + pixel * .5, d))
        * (1 - smoothstep(.27, .60, pixel)) * saturate(density * 6);
}

float Hatch(float2 uv, float weight)
{
    float strokes = LineWeight(uv.x + uv.y * .25, weight);
    float crossLines = LineWeight(uv.y - uv.x * .18, saturate(weight * 2.4 - 1.28));
    return max(strokes, crossLines);
}

// 굵고 가는 붓 자국을 서로 다른 방향으로 놓는다.
float Paint(float2 p)
{
    float block = Field(p * float2(2.1, 3.4));
    float w = smoothstep(.26, .74, block);
    float dry = Field(float2(p.x * 3.1, p.y * 28 + block * 1.3));
    float glaze = Field(float2((p.x - p.y) * 4.8, (p.y + p.x * .32) * 16));
    return .36 * block + .64 * lerp(dry, glaze, w);
}
#endif
