using UnityEngine;

/// <summary>
/// 모든 무기의 공통 기반 클래스
/// 공격 쿨다운, 비용(탄약/스태미나) 확인, 데미지 계산, 장착/해제
/// </summary>
public abstract class Weapon : MonoBehaviour
{
    public WeaponRuntimeData Stats { get; private set; }
    public WeaponData Data => Stats.Data;

    protected Transform Owner { get; private set; }
    protected PlayerRuntimeData PlayerStats { get; private set; }

    private float _nextAttackTime;

    public virtual float AttackInterval => Stats.AttackInterval / Mathf.Max(0.01f, PlayerStats.FireRateMultiplier);

    protected void StartAttackCooldown() => _nextAttackTime = Time.time + AttackInterval;

    public virtual void Initialize(WeaponRuntimeData stats, Transform owner, PlayerRuntimeData playerStats)
    {
        Stats = stats;
        _nextAttackTime = 0f;
        Owner = owner;
        PlayerStats = playerStats;
    }

    /// <summary>
    /// 공격 시도. 쿨다운과 비용을 통과하면 공격
    /// </summary>
    public bool TryAttack()
    {
        if (Time.time < _nextAttackTime || !TryPayCost()) return false;

        StartAttackCooldown();
        PerformAttack();
        return true;
    }

    public virtual void OnEquip() => gameObject.SetActive(true);
    public virtual void OnUnequip() => gameObject.SetActive(false);

    /// <summary>
    /// 공격 비용 지불 (총: 탄약, 근접: 스태미나). 실패하면 공격 안 함
    /// </summary>
    protected virtual bool TryPayCost() => true;

    protected abstract void PerformAttack();

    /// <summary>
    /// 최종 데미지 = 무기 데미지 × 플레이어 데미지 배율 × 추가 배율
    /// </summary>
    /// <summary>
    /// 최종 데미지 계산 + 치명타 판정 (타격마다 호출)
    /// </summary>
    protected int RollDamage(float multiplier, out bool isCritical)
    {
        isCritical = Stats.CritChance > 0f && Random.value < Stats.CritChance;
        if (isCritical) multiplier *= Stats.CritMultiplier;
        return Mathf.RoundToInt(Stats.Damage * PlayerStats.DamageMultiplier * multiplier);
    }
}
