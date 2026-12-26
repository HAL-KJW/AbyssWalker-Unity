#if UNITY_EDITOR || DEBUG
using System;
using UnityEngine;

/// <summary>비교 방 안에서는 이동 없이 같은 순간의 재질과 조명만 바꾼다.</summary>
public sealed class DevRoomLookSection : DevSection
{
    [SerializeField] private DevArtSection art;
    [SerializeField] private string moveLabel = "A방 이동";

    private bool InRoom => _dungeon != null && _dungeon.CurrentRoomPrefab == Data.roomLooks.room;
    private DungeonManager _dungeon;
    private bool _hasRoom;

    protected override void Build()
    {
        if (Data.roomLooks == null || Data.roomLooks.room == null) return;
        Add(() => InRoom ? "원본 복원" : moveLabel, MoveOrReset, () => InRoom && art.IsOriginal,
            () => InRoom || (_hasRoom && _dungeon != null && _dungeon.CanJump && IsPlayable));
        foreach (var preset in Data.roomLooks.presets)
        {
            Add(preset.label, () => art.ShowRoomLook(preset), () => art.CurrentLook == preset,
                () => InRoom && _dungeon.CanJump && (preset.keepLighting || RenderSettings.sun != null) &&
                    preset.stone != null && preset.character != null &&
                    preset.stone.shader.isSupported && preset.character.shader.isSupported);
        }
    }

    public override void Refresh()
    {
        if (Data.roomLooks == null) return;
        if (!ReferenceEquals(_dungeon, DungeonManager.Instance))
        {
            _dungeon = DungeonManager.Instance;
            _hasRoom = _dungeon != null && Array.IndexOf(_dungeon.Data.roomPool, Data.roomLooks.room) >= 0;
        }
        base.Refresh();
    }

    private void MoveOrReset()
    {
        if (InRoom) art.ResetPreview();
        else if (_hasRoom && _dungeon != null && _dungeon.CanJump && IsPlayable)
            _dungeon.JumpToRoom(Data.roomLooks.room);
    }
}
#endif
