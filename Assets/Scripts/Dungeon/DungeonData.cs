using UnityEngine;

/// <summary>
/// 던전 하나의 구성 (방 수, 등장 방, 보상)
/// </summary>
[CreateAssetMenu(menuName = "AbyssWalker/Dungeon", fileName = "Dungeon_")]
public class DungeonData : ScriptableObject
{
    public string displayName = "튜토리얼";

    [Header("방")]
    [Tooltip("일반 전투 방 수 (마지막 방 제외)")]
    [Min(0)] public int combatRoomCount = 4;
    [Tooltip("무작위로 나오는 전투 방 프리팹")]
    public RoomController[] roomPool;
    [Tooltip("마지막 방 (나중에 보스 방). 비우면 전투 방 중 하나")]
    public RoomController finalRoom;
    [Tooltip("최종 방 클리어 후 생성할 포탈. 비우면 결과 화면을 표시한다.")]
    public HubPortal hubPortal;

    [Header("보상")]
    [Tooltip("첫 방 보상")]
    public RewardData firstReward;
    [Tooltip("문 위에 나올 수 있는 보상 종류")]
    public RewardData[] rewardPool;

    [Header("샘플 방 테스트 장비")]
    public WeaponLoadout testLoadout;

    public int TotalRooms => combatRoomCount + 1;
}
