using UnityEngine;

/// <summary>
/// 모든 무기의 부모 클래스
/// 무기마다 고유한 발사 패턴과 효과를 구현하기 위해 상속 구조로 설계
/// </summary>
public abstract class Weapon : MonoBehaviour
{
    [SerializeField] protected Transform firePoint; // 총알이 발사되는 위치

    protected WeaponRuntimeData _stats;        // 무기 런타임 스탯
    protected PlayerRuntimeData _playerStats;  // 플레이어 배율(공격력/공속) 참조용
    private float _lastFireTime; // 마지막 발사 시간

    /// <summary>
    /// 장착/교체시 호출
    /// </summary>
    public void Initialize(WeaponRuntimeData stats, PlayerRuntimeData playerStats)
    {
        _stats = stats;
        _playerStats = playerStats;
    }

    public void TryFire()
    {
        if (!IsCooldownReady()) return;
        _lastFireTime = Time.time;
        Fire();
    }

    protected abstract void Fire();

    /// <summary>
    /// 풀에서 총알을 꺼내 반환 (최종 데미지 = 무기데미지 * 플레이어 배율)
    /// </summary>
    protected Bullet SpawnBullet(Vector3 position, Quaternion rotation)
    {
        Bullet bullet = BulletPool.Instance.Get();
        bullet.transform.position = position;
        bullet.transform.rotation = rotation;

        int finalDamage = Mathf.RoundToInt(_stats.Damage * _playerStats.DamageMultiplier);
        bullet.Initialize(finalDamage, _stats.BulletSpeed, _stats.BulletLifetime);
        bullet.SetPiercing(_stats.IsPiercing);
        return bullet;
    }

    private bool IsCooldownReady()
    {
        // 플레이어 공속 배율이 클수록 쿨다운 짧아짐
        float cooldown = _stats.FireRate / Mathf.Max(0.01f, _playerStats.FireRateMultiplier);
        return Time.time >= _lastFireTime + cooldown;
    }

    public WeaponRuntimeData GetStats()
    {
        return _stats;
    }
}