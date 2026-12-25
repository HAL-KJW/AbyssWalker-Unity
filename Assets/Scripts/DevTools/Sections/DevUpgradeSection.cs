#if UNITY_EDITOR || DEBUG
/// <summary>강화 바로 받기와 초기화. 중첩·슬롯 규칙은 실제 보상과 같다.</summary>
public sealed class DevUpgradeSection : DevSection
{
    protected override void Build()
    {
        var owner = Core.Player.GetComponent<PlayerUpgrades>();
        Add("강화 초기화 (체력도 회복)", Core.ResetRun, null, () => IsPlayable && !Core.IsTraveling);
        foreach (UpgradeData upgrade in Data.upgrades.Upgrades)
            Add(() => $"{upgrade.displayName} {owner.GetStack(upgrade)}/{upgrade.maxStack}",
                () => owner.Acquire(upgrade),
                () => owner.GetStack(upgrade) > 0,
                () => IsPlayable && owner.CanReceive(upgrade));
    }
}
#endif
