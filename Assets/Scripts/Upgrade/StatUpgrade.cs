using UnityEngine;

public enum UpgradeStat
{
    MaxHealth,     // 최대 체력 + (그만큼 회복)
    MaxStamina,    // 최대 스태미나 +
    StaminaRegen,  // 스태미나 회복 x
    RangedDamage,  // 총 데미지 +
    MeleeDamage,   // 근접 데미지 +
    AttackSpeed,   // 공격 속도 x
    MagazineSize,  // 탄창 +
    ReloadSpeed,   // 장전 속도 x
}

/// <summary>
/// 단순 수치 강화 (더하기 또는 곱하기는 스탯 종류에 따름)
/// </summary>
[CreateAssetMenu(menuName = "AbyssWalker/Upgrade/Stat", fileName = "Upgrade_")]
public class StatUpgrade : UpgradeData
{
    [Header("효과")]
    public UpgradeStat stat;
    [Tooltip("더하는 값 또는 곱하는 배율 (x 표시된 스탯)")]
    public float value = 1f;

    public override void Apply(in UpgradeContext c)
    {
        switch (stat)
        {
            case UpgradeStat.MaxHealth:
                c.Stats.AddMaxHealth(Mathf.RoundToInt(value));
                c.Health.Heal(Mathf.RoundToInt(value));
                break;
            case UpgradeStat.MaxStamina: c.Stats.AddMaxStamina(value); break;
            case UpgradeStat.StaminaRegen: c.Stats.MultiplyStaminaRegen(value); break;
            case UpgradeStat.RangedDamage: c.Weapons.Ranged.Stats.AddDamage(Mathf.RoundToInt(value)); break;
            case UpgradeStat.MeleeDamage: c.Weapons.Melee.Stats.AddDamage(Mathf.RoundToInt(value)); break;
            case UpgradeStat.AttackSpeed: c.Stats.MultiplyFireRate(value); break;
            case UpgradeStat.MagazineSize: c.Weapons.Ranged.RangedStats.AddMagazineSize(Mathf.RoundToInt(value)); break;
            case UpgradeStat.ReloadSpeed: c.Weapons.Ranged.RangedStats.MultiplyReloadSpeed(value); break;
        }
    }
}
