using UnityEngine;

/// <summary>
/// 함께 지급하는 총·근접 무기 묶음 (스탯 데이터 + 손에 드는 소품·모션)
/// </summary>
[CreateAssetMenu(fileName = "Loadout_", menuName = "Weapon/Loadout")]
public class WeaponLoadout : ScriptableObject
{
    public string displayName;
    public RangedWeaponData ranged;
    public MeleeWeaponData melee;
    [Tooltip("소품·전용 모션·효과가 든 프리팹")]
    public WeaponTrial rig;
}
