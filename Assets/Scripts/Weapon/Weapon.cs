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

    public virtual void Initialize(WeaponRuntimeData stats, Transform owner, PlayerRuntimeData playerStats)
    {
        Stats = stats;
        Owner = owner;
        PlayerStats = playerStats;
    }

    /// <summary>
    /// 공격 시도. 쿨다운과 비용을 통과하면 공격
    /// </summary>
    public bool TryAttack()
    {
        if (Time.time < _nextAttackTime || !TryPayCost()) return false;

        // 플레이어 공속 배율이 클수록 간격이 짧아짐
        _nextAttackTime = Time.time + Stats.AttackInterval / Mathf.Max(0.01f, PlayerStats.FireRateMultiplier);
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
    protected int CalculateDamage(float multiplier = 1f)
    {
        return Mathf.RoundToInt(Stats.Damage * PlayerStats.DamageMultiplier * multiplier);
    }
}
