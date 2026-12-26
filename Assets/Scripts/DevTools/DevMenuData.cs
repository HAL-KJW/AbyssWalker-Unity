#if UNITY_EDITOR || DEBUG
using System;
using UnityEngine;

/// <summary>
/// 개발자 메뉴에 나올 항목과 수치. 스테이지·적·무기를 추가하면 목록에 넣기만 하면 된다.
/// </summary>
[CreateAssetMenu(menuName = "AbyssWalker/Dev/Dev Menu", fileName = "DevMenuData")]
public sealed class DevMenuData : ScriptableObject
{
    [Serializable]
    public struct StageShortcut
    {
        public string label;
        public StageData stage;
    }

    [Serializable]
    public struct ArtStyle
    {
        public string label;
        public Material material;
    }

    [Header("이동")]
    public StageShortcut[] stages;
    [Tooltip("던전 목록에 없는 확인용 방. 일반 전투방이 있는 던전에서만 나온다.")]
    public RoomController[] extraRooms;

    [Header("전투")]
    public EnemyController[] enemies;
    [Tooltip("플레이어 정면으로 이만큼 떨어진 곳에 소환(m)")]
    [Min(0f)] public float spawnDistance = 6f;
    [Tooltip("소환 위치 근처에서 걸을 수 있는 바닥을 찾는 반경(m)")]
    [Min(0.1f)] public float spawnSearchRadius = 6f;

    [Header("무기·강화")]
    public string defaultLoadoutName = "권총·단검";
    public WeaponLoadout[] loadouts;
    public UpgradePool upgrades;

    [Header("시간")]
    public float[] gameSpeeds = { 0.25f, 0.5f, 0.75f, 1f, 1.5f, 2f };

    [Header("화풍 미리보기")]
    public ArtStyle[] artStyles = Array.Empty<ArtStyle>();
    public DevRoomLooks roomLooks;
}
#endif
