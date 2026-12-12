using UnityEngine;

/// <summary>
/// 단발/다발 기본무기(권총같은)
/// </summary>
public class Gun : Weapon
{
    protected override void Fire()
    {
        int count = _stats.BulletCount;

        if (count <= 1)
        {
            SpawnBullet(firePoint.position, firePoint.rotation);
            return;
        }

        // 정중앙 기준 부채꼴로 분산
        float spread = _stats.SpreadAngle;
        float startAngle = -spread * 0.5f;
        float step = spread / (count - 1);

        for (int i = 0; i < count; i++)
        {
            Quaternion rot = firePoint.rotation * Quaternion.Euler(0f, startAngle + step * i, 0f);
            SpawnBullet(firePoint.position, rot);
        }
    }
}