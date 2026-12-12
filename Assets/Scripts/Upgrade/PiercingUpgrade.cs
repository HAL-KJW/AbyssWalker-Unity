using UnityEngine;

/// <summary>
/// 행동 슬롯 예시: 총알이 적을 관통
/// </summary>
[CreateAssetMenu(menuName = "AbyssWalker/Upgrade/Piercing", fileName = "Upgrade_Piercing")]
public class PiercingUpgrade : UpgradeData
{
    private void Reset() => slot = UpgradeSlot.RangedAttack;

    public override void Apply(in UpgradeContext c) => c.Weapons.Ranged.RangedStats.SetPiercing(true);
}
