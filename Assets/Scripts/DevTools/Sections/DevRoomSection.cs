#if UNITY_EDITOR || DEBUG
using System;

/// <summary>현재 던전 안에서 방 이동·재시작. 던전이 바뀌면 목록을 다시 만든다.</summary>
public sealed class DevRoomSection : DevSection
{
    private const string PrefabPrefix = "Room_";

    private DungeonManager _dungeon;

    protected override void Build() { } // 던전에 들어간 뒤 Refresh에서 만든다

    public override void Refresh()
    {
        // 씬을 옮기면 파괴된 던전도 null과 같다고 나오므로 참조로 비교한다.
        if (!ReferenceEquals(_dungeon, DungeonManager.Instance))
        {
            _dungeon = DungeonManager.Instance;
            ClearButtons();
            if (_dungeon != null) AddRooms();
        }
        base.Refresh();
    }

    private void AddRooms()
    {
        DungeonData dungeon = _dungeon.Data;
        Add("현재 방 재시작", () => Move(_dungeon.RestartRoom), null, CanMove);
        if (dungeon.finalRoom != null)
            AddRoom(dungeon.finalRoom, dungeon.finalRoom.HasBoss ? "보스방" : "마지막 방");
        if (dungeon.combatRoomCount == 0) return;

        foreach (RoomController room in dungeon.roomPool) AddRoom(room, NameOf(room));
        foreach (RoomController room in Data.extraRooms) AddRoom(room, NameOf(room) + " (샘플)");
    }

    private void AddRoom(RoomController room, string label) =>
        Add(label, () => Move(() => _dungeon.JumpToRoom(room)), () => _dungeon.CurrentRoomPrefab == room, CanMove);

    private bool CanMove() => _dungeon != null && _dungeon.CanJump;

    private void Move(Action move)
    {
        // 사망·보상 화면에서도 바로 다시 시험할 수 있게 한다.
        if (!IsPlayable)
        {
            if (GameManager.Instance.CurrentState == GameState.GameOver) Core.Player.ResetVitals();
            GameManager.Instance.SetState(GameState.Playing);
        }
        move();
    }

    private static string NameOf(RoomController room) => room.name.Replace(PrefabPrefix, string.Empty);
}
#endif
