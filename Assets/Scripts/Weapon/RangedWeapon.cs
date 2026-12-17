using System;
using System.Collections;
using UnityEngine;

public interface IRangedAim
{
    Quaternion GetShotRotation(Transform muzzle);
}

/// <summary>
/// 원거리 무기 (권총, 라이플, 샷건, 스나이퍼)
/// 탄창·장전, 다발(부채꼴) 발사
/// </summary>
public class RangedWeapon : Weapon
{
    [SerializeField] private Transform firePoint; // 총알이 나가는 위치

    private IRangedAim _aim;
    private RangedWeaponRuntimeData _rangedStats;
    private float _reloadEndTime;

    public int CurrentAmmo { get; private set; }
    public bool IsReloading { get; private set; }

    public event Action<int, int> OnAmmoChanged; // (현재 탄약, 탄창 크기) - UI용
    public event Action OnFired;
    public event Action<bool> OnReloadStateChanged; // 장전 시작(true)/종료(false) - UI용

    public override void Initialize(WeaponRuntimeData stats, Transform owner, PlayerRuntimeData playerStats)
    {
        base.Initialize(stats, owner, playerStats);
        _aim = owner != null ? owner.GetComponent<IRangedAim>() : null;
        _rangedStats = (RangedWeaponRuntimeData)stats;
        _rangedStats.OnStatsChanged += NotifyAmmo; // 탄창 강화 시 UI 갱신
        Refill();
    }

    public RangedWeaponRuntimeData RangedStats => _rangedStats;

    private void Update()
    {
        if (IsReloading && Time.time >= _reloadEndTime) Refill();
    }

    public void StartReload()
    {
        if (IsReloading || CurrentAmmo >= _rangedStats.MagazineSize) return;

        _reloadEndTime = Time.time + _rangedStats.ReloadTime;
        SetReloading(true);
    }

    /// <summary>
    /// 탄창 즉시 가득 채움 (장전 완료, 총으로 교체 시)
    /// </summary>
    public void Refill()
    {
        SetReloading(false);
        CurrentAmmo = _rangedStats.MagazineSize;
        NotifyAmmo();
    }

    /// <summary>
    /// 탄약 소모 없이 연발 (교체 스킬용)
    /// </summary>
    public void FireBurst(int shots, float interval, float damageMultiplier = 1f)
    {
        StartCoroutine(FireBurstRoutine(shots, interval, damageMultiplier));
    }

    public override void OnUnequip()
    {
        SetReloading(false); // 교체하면 장전 취소 (다시 꺼낼 때 Refill)
        base.OnUnequip();
    }

    protected override bool TryPayCost()
    {
        if (IsReloading) return false;

        if (CurrentAmmo <= 0)
        {
            StartReload(); // 빈 탄창이면 자동 장전
            return false;
        }

        CurrentAmmo--;
        NotifyAmmo();
        return true;
    }

    protected override void PerformAttack()
    {
        FirePattern(1f);
        if (CurrentAmmo <= 0) StartReload();
    }

    private IEnumerator FireBurstRoutine(int shots, float interval, float damageMultiplier)
    {
        var wait = new WaitForSeconds(interval);
        for (int i = 0; i < shots; i++)
        {
            FirePattern(damageMultiplier);
            if (i < shots - 1) yield return wait;
        }
    }

    /// <summary>
    /// 이번 조준 방향을 중심으로 부채꼴 발사
    /// </summary>
    private void FirePattern(float damageMultiplier)
    {
        OnFired?.Invoke();
        int count = _rangedStats.BulletCount;
        Quaternion baseRotation = _aim?.GetShotRotation(firePoint) ?? firePoint.rotation;

        if (count <= 1)
        {
            SpawnBullet(baseRotation, damageMultiplier);
            return;
        }

        float spread = _rangedStats.SpreadAngle;
        float startAngle = -spread * 0.5f;
        float step = spread / (count - 1);

        for (int i = 0; i < count; i++)
        {
            SpawnBullet(baseRotation * Quaternion.Euler(0f, startAngle + step * i, 0f), damageMultiplier);
        }
    }

    private void SpawnBullet(Quaternion rotation, float damageMultiplier)
    {
        int damage = RollDamage(damageMultiplier, out bool isCritical); // 총알마다 치명타 판정
        Bullet bullet = BulletPool.For(BulletOwner.Player).Get();
        bullet.transform.SetPositionAndRotation(firePoint.position, rotation);
        bullet.Initialize(damage, _rangedStats.BulletSpeed, _rangedStats.BulletLifetime, isCritical);
        bullet.SetPiercing(_rangedStats.IsPiercing);
    }

    private void SetReloading(bool value)
    {
        if (IsReloading == value) return;
        IsReloading = value;
        OnReloadStateChanged?.Invoke(value);
    }

    private void NotifyAmmo() => OnAmmoChanged?.Invoke(CurrentAmmo, _rangedStats.MagazineSize);
}
