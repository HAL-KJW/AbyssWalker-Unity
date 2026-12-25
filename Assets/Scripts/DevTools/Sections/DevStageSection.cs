#if UNITY_EDITOR || DEBUG
/// <summary>스테이지(씬) 바로 가기. 현재 스테이지를 누르면 처음부터 다시 시작한다.</summary>
public sealed class DevStageSection : DevSection
{
    protected override void Build()
    {
        foreach (DevMenuData.StageShortcut shortcut in Data.stages)
            Add(shortcut.label, () => Core.Travel(shortcut.stage), () => Core.Stage == shortcut.stage, CanTravel);
    }

    private bool CanTravel() =>
        !Core.IsTraveling && (DungeonManager.Instance == null || DungeonManager.Instance.CanJump);
}
#endif
