using UnityEngine;

/// <summary>
/// 원거리: 예고 후 정면으로 적 탄 발사 (적 탄 풀 사용)
/// </summary>
public class RangedEnemyAttack : EnemyAttackBase
{
    [SerializeField] private Transform firePoint;
    [SerializeField] private float bulletSpeed = 12f;
    [SerializeField] private float bulletLifetime = 3f;
    [SerializeField] private HitStrength hitStrength = HitStrength.Light;
    [Tooltip("한 번에 쏘는 탄 수")]
    [SerializeField, Min(1)] private int bulletCount = 1;
    [Tooltip("여러 발일 때 퍼지는 각도")]
    [SerializeField] private float spreadAngle = 20f;
    [Tooltip("예고선 길이")]
    [SerializeField] private float aimLineLength = 8f;
    [SerializeField] private float aimLineWidth = 0.3f;

    protected override float TelegraphLength => aimLineLength;
    protected override float TelegraphWidth => aimLineWidth;

    public override void Execute(Transform target)
    {
        base.Execute(target);
        BulletPool pool = BulletPool.For(BulletOwner.Enemy);
        if (pool == null) return;

        Transform origin = firePoint != null ? firePoint : transform;
        float step = bulletCount > 1 ? spreadAngle / (bulletCount - 1) : 0f;
        float start = bulletCount > 1 ? -spreadAngle * 0.5f : 0f;

        for (int i = 0; i < bulletCount; i++)
        {
            Bullet bullet = pool.Get();
            bullet.transform.SetPositionAndRotation(origin.position, transform.rotation * Quaternion.Euler(0f, start + step * i, 0f));
            bullet.Initialize(Damage, bulletSpeed, bulletLifetime, strength: hitStrength);
        }
    }
}
