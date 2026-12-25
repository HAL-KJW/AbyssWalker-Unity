#if UNITY_EDITOR || DEBUG
/// <summary>무기 바로 장착. 다른 스테이지로 가도 유지하며 해금 상태는 바꾸지 않는다.</summary>
public sealed class DevLoadoutSection : DevSection
{
    protected override void Build()
    {
        AddLoadout(null, Data.defaultLoadoutName);
        foreach (WeaponLoadout loadout in Data.loadouts) AddLoadout(loadout, loadout.displayName);
    }

    private void AddLoadout(WeaponLoadout loadout, string label) =>
        Add(label, () => Equip(loadout), () => Core.Player.Loadout.Current == loadout, () => IsPlayable);

    private void Equip(WeaponLoadout loadout)
    {
        if (Core.Player.Loadout.TryEquip(loadout)) Core.Profile.Select(loadout);
    }
}
#endif
