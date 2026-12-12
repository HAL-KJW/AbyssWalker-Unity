using UnityEngine;

/// <summary>
/// 근접 무기 런타임 스탯
/// </summary>
public class MeleeWeaponRuntimeData : WeaponRuntimeData
{
    public float AttackRange { get; private set; }
    public float AttackAngle { get; private set; }
    public float StaminaCost { get; private set; }

    public MeleeWeaponRuntimeData(MeleeWeaponData data) : base(data)
    {
        AttackRange = data.attackRange;
        AttackAngle = data.attackAngle;
        StaminaCost = data.staminaCost;
    }

    public void AddAttackRange(float amount)
    {
        AttackRange = Mathf.Max(0.1f, AttackRange + amount);
        NotifyChanged();
    }

    /// <summary>
    /// 스태미나 소모 배율 (0.8 = 20% 감소)
    /// </summary>
    public void MultiplyStaminaCost(float multiplier)
    {
        StaminaCost = Mathf.Max(0f, StaminaCost * multiplier);
        NotifyChanged();
    }
}
