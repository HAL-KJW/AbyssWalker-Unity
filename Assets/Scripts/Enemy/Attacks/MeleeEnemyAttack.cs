using UnityEngine;

/// <summary>
/// 근접: 예고 후 정면 사각 범위 한 번 타격
/// </summary>
public class MeleeEnemyAttack : EnemyAttackBase
{
    [Tooltip("정면 타격 길이")]
    [SerializeField] private float hitLength = 2f;
    [Tooltip("타격 폭")]
    [SerializeField] private float hitWidth = 1.6f;
    [SerializeField] private HitStrength hitStrength = HitStrength.Light;

    private static readonly Collider[] HitBuffer = new Collider[4];
    private readonly ObstacleHits _obstacles = new();

    protected override float TelegraphLength => hitLength;
    protected override float TelegraphWidth => hitWidth;

    public override void Execute(Transform target)
    {
        base.Execute(target);
        Vector3 center = transform.position + transform.forward * (hitLength * 0.5f);
        Vector3 halfExtents = new Vector3(hitWidth * 0.5f, 1f, hitLength * 0.5f);
        _obstacles.Begin();
        _obstacles.Box(center, halfExtents, transform.rotation, Damage);
        int count = Physics.OverlapBoxNonAlloc(center, halfExtents, HitBuffer, transform.rotation, targetMask, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
        {
            HitBuffer[i].GetComponentInParent<IDamageable>()?.TakeDamage(Damage, strength: hitStrength);
        }
    }
}
