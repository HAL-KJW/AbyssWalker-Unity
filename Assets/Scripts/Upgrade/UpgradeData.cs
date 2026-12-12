using UnityEngine;

/// <summary>
/// 강화가 붙는 자리. 행동 슬롯은 하나만, 패시브는 여러 개
/// </summary>
public enum UpgradeSlot { Passive, RangedAttack, MeleeAttack, Dodge, Swap }

public enum UpgradeRarity { Common, Rare, Epic }

/// <summary>
/// 강화 적용에 필요한 대상들
/// </summary>
public readonly struct UpgradeContext
{
    public readonly PlayerRuntimeData Stats;
    public readonly PlayerHealth Health;
    public readonly WeaponSystem Weapons;

    public UpgradeContext(PlayerRuntimeData stats, PlayerHealth health, WeaponSystem weapons)
    {
        Stats = stats;
        Health = health;
        Weapons = weapons;
    }
}

/// <summary>
/// 강화 하나 (보상 카드). 효과는 하위 클래스에서 구현
/// </summary>
public abstract class UpgradeData : ScriptableObject
{
    [Header("표시")]
    public string displayName;
    [TextArea] public string description;
    public Sprite icon;
    public UpgradeRarity rarity;

    [Header("규칙")]
    public UpgradeSlot slot;
    [Tooltip("이 무기를 들고 있을 때만 등장. 비우면 공통 강화")]
    public WeaponData requiredWeapon;
    [Tooltip("최대 중첩 횟수 (행동 슬롯은 1)")]
    [Min(1)] public int maxStack = 1;

    public abstract void Apply(in UpgradeContext context);
}
