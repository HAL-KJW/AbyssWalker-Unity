#ifndef ABYSS_DEV_ROOM_SHADOW
#define ABYSS_DEV_ROOM_SHADOW
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

float3 _LightDirection, _LightPosition;

float4 ShadowVert(float3 vertex : POSITION, float3 normal : NORMAL) : SV_POSITION
{
    float3 p = TransformObjectToWorld(vertex);
    #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
        float3 dir = normalize(_LightPosition - p);
    #else
        float3 dir = _LightDirection;
    #endif
    #if defined(ROOM_SKIN)
        float3 n = TransformObjectToWorldNormal(normal);
    #else
        // 방의 석조 메시는 법선이 없다.
        float3 n = 0;
    #endif
    return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(p, n, dir)));
}

half4 ShadowFrag() : SV_Target { return 0; }
#endif
