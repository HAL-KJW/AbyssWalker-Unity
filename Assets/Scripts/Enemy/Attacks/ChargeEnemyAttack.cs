using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// 돌진: 예고 후 정면으로 직선 돌진, 부딪히면 1회 데미지
/// NavMesh 위에서만 이동 (벽 통과 방지)
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class ChargeEnemyAttack : EnemyAttackBase
{
    [SerializeField] private float chargeDistance = 7f;
    [SerializeField] private float chargeSpeed = 16f;
    [Tooltip("돌진 판정 반경")]
    [SerializeField] private float hitRadius = 0.8f;
    [SerializeField] private HitStrength hitStrength = HitStrength.Heavy;

    private static readonly Collider[] HitBuffer = new Collider[4];
    private readonly ObstacleHits _obstacles = new();

    private NavMeshAgent _agent;
    private float _traveled;
    private bool _hasHit;

    protected override float TelegraphLength => chargeDistance;
    protected override float TelegraphWidth => hitRadius * 2f;
    public override float ExpectedDuration => chargeSpeed > 0f ? chargeDistance / chargeSpeed : 0f;

    private void Awake() => _agent = GetComponent<NavMeshAgent>();

    public override void Execute(Transform target)
    {
        base.Execute(target);
        _traveled = 0f;
        _hasHit = false;
        _obstacles.Begin();
    }

    public override bool Tick(float deltaTime)
    {
        float step = chargeSpeed * deltaTime;
        Vector3 before = transform.position;
        _obstacles.Box(before + transform.forward * (step * 0.5f),
            new Vector3(hitRadius, hitRadius, hitRadius + step * 0.5f), transform.rotation, Damage);
        _agent.Move(transform.forward * step);
        float moved = (transform.position - before).magnitude;
        _traveled += step;

        if (!_hasHit) CheckHit();

        // 거리 다 갔거나 벽에 막히면 종료
        return _traveled >= chargeDistance || moved < step * 0.1f;
    }

    private void CheckHit()
    {
        int count = Physics.OverlapSphereNonAlloc(transform.position, hitRadius, HitBuffer, targetMask, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
        {
            IDamageable damageable = HitBuffer[i].GetComponentInParent<IDamageable>();
            if (damageable == null) continue;
            damageable.TakeDamage(Damage, strength: hitStrength);
            _hasHit = true;
            return;
        }
    }
}
