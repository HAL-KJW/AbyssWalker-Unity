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
    public sealed class Preset
    {
        public string label;
        public Material stone;
        public Material character;
        [Tooltip("주광, 그림자 설정, 심연의 안개와 문양을 원래대로 둔다.")]
        public bool keepLighting;
        [Tooltip("원본 UV를 공유하는 재질은 한 번만 등록한다.")]
        public SurfaceMap[] surfaces = Array.Empty<SurfaceMap>();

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
