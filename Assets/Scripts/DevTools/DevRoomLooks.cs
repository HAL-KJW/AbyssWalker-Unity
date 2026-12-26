#if UNITY_EDITOR || DEBUG
using System;
using UnityEngine;

/// <summary>비교할 방과 원본 재질, 화풍별 빛과 표면 설정.</summary>
[CreateAssetMenu(menuName = "AbyssWalker/Dev/Room Looks", fileName = "DevRoomLooks")]
public sealed class DevRoomLooks : ScriptableObject
{
    [Serializable]
    public struct SurfaceMap
    {
        public Texture2D original;
        public Texture2D replacement;
    }

    [Serializable]
    public struct EffectPair
    {
        public Material original;
        public Material replacement;
    }

    [Serializable]
    public sealed class Preset
    {
        public string label;
        public Material stone;
        public Material character;
        [Tooltip("주인공이 적과 겹칠 때 구분할 전용 재질. 비워 두면 공용 캐릭터 재질을 쓴다.")]
        public Material player;
        [Tooltip("카메라 깊이로 그리는 먹선. 지정하면 모델 외곽선을 대신한다.")]
        public Material linework;
        [Tooltip("주광과 그림자 설정을 원래대로 둔다.")]
        public bool keepLighting;
        [Tooltip("원래 조명을 쓸 때도 절벽·심연·문양 재질만 따로 색칠한다.")]
        public bool tintBackground;
        [Tooltip("원본 UV를 공유하는 재질은 한 번만 등록한다.")]
        public SurfaceMap[] surfaces = Array.Empty<SurfaceMap>();
        [Tooltip("공격 예고·탄환·궤적의 표시 재질만 교체한다.")]
        public EffectPair[] effects = Array.Empty<EffectPair>();

        [Header("화풍 미리보기에서 전투만 적용")]
        [Tooltip("필터를 지정하면 주인공·적·전투 이펙트만 조합한 버튼이 생긴다.")]
        public Material combatFilter;
        public string combatLabel;

        public Texture Resolve(Texture source)
        {
            if (source == null) return null;
            foreach (var map in surfaces)
                if (map.original == source && map.replacement != null) return map.replacement;
            return source;
        }

        [Header("주광과 그림자")]
        public Vector2 sunAngles;
        public Color sunColor;
        [Min(0)] public float intensity;
        public LightShadows shadows;
        [Range(0, 1)] public float shadowStrength;

        [Header("돌바닥에 비치는 빛")]
        [Tooltip("방의 +Z축에서 시계 방향으로 잰 빛줄기의 수직 방향")]
        public float angle;
        [Tooltip("방 중심에서 세 빛줄기의 중심선까지 거리(m)")]
        public Vector3 bands;
        [Min(0.01f)] public float width;

        [Header("심연과 문양")]
        [ColorUsage(false, true)] public Color mist;
        [ColorUsage(false, true)] public Color darkMist;
        [ColorUsage(false, true)] public Color cliff;
        [ColorUsage(false, true)] public Color inlay;
    }

    public RoomController room;
    public Material floor;
    public Material[] masonry;
    public Material[] ornaments;
    public Material[] abyss;
    public Material[] characters;
    public Preset[] presets;
}
#endif
