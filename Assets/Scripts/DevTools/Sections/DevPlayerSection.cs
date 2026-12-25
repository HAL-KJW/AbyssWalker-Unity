#if UNITY_EDITOR || DEBUG
/// <summary>무적, 스태미나, 교체 쿨타임, 회복</summary>
public sealed class DevPlayerSection : DevSection
{
    protected override void Build()
    {
        var health = Core.Player.GetComponent<PlayerHealth>();
        var stamina = Core.Player.GetComponent<PlayerStamina>();
        var weapons = Core.Player.GetComponent<WeaponSystem>();

        Add("무적", () => health.GodMode = !health.GodMode, () => health.GodMode);
        Add("스태미나 무한", () => stamina.IsUnlimited = !stamina.IsUnlimited, () => stamina.IsUnlimited);
        Add("교체 쿨타임 없음", () => weapons.IgnoreSwapCooldown = !weapons.IgnoreSwapCooldown,
            () => weapons.IgnoreSwapCooldown);
        Add("체력 전부 회복", () => health.Heal(int.MaxValue / 2), null, () => IsPlayable);
    }
}
#endif
