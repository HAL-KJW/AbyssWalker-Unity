using System;
using System.Collections.Generic;
using UnityEngine;

public interface IMeleeSequence
{
    bool IsActive { get; }
    void BeginAttack();
    void Move(Vector3 direction);
    void Cancel();
}

/// <summary>
/// 근접 무기 (단검, 카타나, 둔기, 너클)
/// 전방 부채꼴 범위 판정, 공격마다 스태미나 소모
/// </summary>
public class MeleeWeapon : Weapon
{
    [SerializeField] private LayerMask hitMask; // 타격 대상 레이어 (Enemy)

    private const int MaxHits = 16;
    private static readonly Collider[] HitBuffer = new Collider[MaxHits]; // 판정용 재사용 버퍼 (GC 방지)

    private MeleeWeaponRuntimeData _meleeStats;
    private PlayerStamina _stamina;
    private float _nextHitMultiplier = 1f; // 다음 1타 추가 배율 (교체 스킬 등)
    private readonly HashSet<IDamageable> _struck = new(MaxHits);

    public IMeleeSequence Sequence { get; set; }
    public int HitMask => hitMask;
    public event Action<Vector3> OnContact;

    public event Action<float, float> OnSwing; // (범위, 각도) - 휘두르기 이펙트용

    // 컴포넌트를 처음 붙일 때 기본 타격 레이어 지정
    private void Reset() => hitMask = LayerMask.GetMask("Enemy");

    public override void Initialize(WeaponRuntimeData stats, Transform owner, PlayerRuntimeData playerStats)
    {
        base.Initialize(stats, owner, playerStats);
        _meleeStats = (MeleeWeaponRuntimeData)stats;
        _nextHitMultiplier = 1f;
        _stamina = owner.GetComponent<PlayerStamina>();
    }

    /// <summary>
    /// 비용 없이 즉시 타격 (교체 스킬용)
    /// </summary>
    public void StrikeFree(float damageMultiplier = 1f, int blockers = 0) => HitArc(damageMultiplier, blockers);

    public void SetNextHitMultiplier(float multiplier) => _nextHitMultiplier = multiplier;

    protected override bool TryPayCost()
    {
        if (Sequence is { IsActive: true }) return false;
        return _stamina == null || _stamina.TryConsume(_meleeStats.StaminaCost);
    }

    public override void OnUnequip()
    {
        Sequence?.Cancel();
        base.OnUnequip();
    }

    protected override void PerformAttack()
    {
        if (Sequence != null)
        {
            Sequence.BeginAttack();
            return;
        }
        HitArc(_nextHitMultiplier);
        _nextHitMultiplier = 1f;
    }

    /// <summary>
    /// 플레이어 정면 부채꼴 안의 적에게 데미지
    /// </summary>
    private void HitArc(float damageMultiplier, int blockers = 0)
    {
        Vector3 origin = Owner.position;
        Vector3 forward = Owner.forward;
        float halfAngle = _meleeStats.AttackAngle * 0.5f;
        OnSwing?.Invoke(_meleeStats.AttackRange, _meleeStats.AttackAngle);

        _struck.Clear();
        int count = Physics.OverlapSphereNonAlloc(origin, _meleeStats.AttackRange, HitBuffer, hitMask, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
        {
            Collider target = HitBuffer[i];
            Vector3 toTarget = target.transform.position - origin;
            toTarget.y = 0f;

            if (Vector3.Angle(forward, toTarget) > halfAngle) continue;

            IDamageable damageable = target.GetComponentInParent<IDamageable>();
            if (damageable == null) continue;
            Vector3 contact = target.ClosestPoint(origin);
            if (blockers != 0 && Physics.Linecast(origin, contact, out RaycastHit hit, blockers,
                    QueryTriggerInteraction.Ignore) && hit.collider != target) continue;
            ApplyHit(damageable, contact, damageMultiplier);
        }
    }

    internal void BeginSweep() => _struck.Clear();

    internal void ApplyHit(IDamageable target, Vector3 contact, float multiplier)
    {
        if (!_struck.Add(target)) return;
        OnContact?.Invoke(contact);
        int damage = RollDamage(multiplier, out bool critical);
        target.TakeDamage(damage, critical);
    }

#if UNITY_EDITOR
    // 씬 뷰에서 공격 범위 확인용
    private void OnDrawGizmosSelected()
    {
        if (_meleeStats == null || Owner == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(Owner.position, _meleeStats.AttackRange);
    }
#endif
}
