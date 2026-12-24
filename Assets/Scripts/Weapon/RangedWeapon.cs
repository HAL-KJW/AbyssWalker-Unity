using System;
using UnityEngine;

public interface IRangedAim
{
    Quaternion GetShotRotation(Transform muzzle);
    void AlignMuzzle(Transform muzzle);
    Collider GetMuzzleBlocker(Transform muzzle);
}

/// <summary>
/// 원거리 무기 (권총, 라이플, 샷건, 스나이퍼)
/// 탄창·장전, 다발(부채꼴) 발사
/// </summary>
public class RangedWeapon : Weapon
{
    [SerializeField] private Transform firePoint; // 총알이 나가는 위치

    public Transform AnimatedMuzzle { get; set; }
    public bool TrackMuzzle { get; set; }
    private bool _shotPending;

    private IRangedAim _aim;
    private RangedWeaponRuntimeData _rangedStats;
    private float _reloadEndTime;
    private float _reloadDuration;
    private float _boostEndTime;
    private float _boostMultiplier;
    private PlayerHealth _health;

    public override float AttackInterval => Time.time < _boostEndTime
        ? base.AttackInterval / _boostMultiplier : base.AttackInterval;
    public float ReloadProgress => IsReloading
        ? Mathf.Clamp01(1f - (_reloadEndTime - Time.time) / _reloadDuration) : 0f;

    public int CurrentAmmo { get; private set; }
    public bool IsReloading { get; private set; }

    public event Action<int, int> OnAmmoChanged; // (현재 탄약, 탄창 크기) - UI용
    public event Action OnFired;
    public event Action<Bullet> OnLaunched;
    public event Action<bool> OnReloadStateChanged; // 장전 시작(true)/종료(false) - UI용

    public override void Initialize(WeaponRuntimeData stats, Transform owner, PlayerRuntimeData playerStats)
    {
        ClearTransientState();
        if (_rangedStats != null) _rangedStats.OnStatsChanged -= NotifyAmmo;
        if (_health != null) _health.OnDeath -= ClearTransientState;

        base.Initialize(stats, owner, playerStats);
        _health = owner != null ? owner.GetComponent<PlayerHealth>() : null;
        if (_health != null) _health.OnDeath += ClearTransientState;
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

        _reloadDuration = _rangedStats.ReloadTime;
        if (_reloadDuration <= 0f)
        {
            Refill();
            return;
        }

        _reloadEndTime = Time.time + _reloadDuration;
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

    // 교체탄은 탄창과 산탄 수에 관계없이 한 발만 쏜다.
    public void FireSwapShot(float damageMultiplier, float fireRateMultiplier, float duration, Gradient trailColor)
    {
        _boostMultiplier = Mathf.Max(1f, fireRateMultiplier);
        _boostEndTime = Time.time + duration;
        StartAttackCooldown();
        FirePattern(damageMultiplier, 1, trailColor);
    }

    private void OnDisable() => ClearTransientState();

    private void ClearTransientState()
    {
        _shotPending = false;
        TrackMuzzle = false;
        _boostEndTime = 0f;
        SetReloading(false);
    }

    private void OnDestroy()
    {
        if (_health != null) _health.OnDeath -= ClearTransientState;
        if (_rangedStats != null) _rangedStats.OnStatsChanged -= NotifyAmmo;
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
        if (AnimatedMuzzle != null)
        {
            _shotPending = true;
            OnFired?.Invoke();
            return;
        }
        FirePattern(1f, _rangedStats.BulletCount);
        if (CurrentAmmo <= 0) StartReload();
    }

    // Animator가 손과 총구를 갱신한 뒤 같은 프레임에 발사한다.
    private void LateUpdate()
    {
        if (!_shotPending)
        {
            if (TrackMuzzle && !IsReloading && Time.deltaTime > 0f) _aim?.AlignMuzzle(AnimatedMuzzle);
            return;
        }
        _shotPending = false;
        _aim?.AlignMuzzle(AnimatedMuzzle);
        Launch(AnimatedMuzzle, 1f, _rangedStats.BulletCount, null);
        if (CurrentAmmo <= 0) StartReload();
    }

    /// <summary>
    /// 이번 조준 방향을 중심으로 부채꼴 발사
    /// </summary>
    private void FirePattern(float damageMultiplier, int count, Gradient trailColor = null)
    {
        OnFired?.Invoke();
        Launch(firePoint, damageMultiplier, count, trailColor);
    }

    private void Launch(Transform muzzle, float damageMultiplier, int count, Gradient trailColor)
    {
        Quaternion baseRotation = _aim?.GetShotRotation(muzzle) ?? muzzle.rotation;

        if (count <= 1)
        {
            SpawnBullet(muzzle.position, baseRotation, damageMultiplier, trailColor);
            return;
        }

        float spread = _rangedStats.SpreadAngle;
        float startAngle = -spread * 0.5f;
        float step = spread / (count - 1);

        for (int i = 0; i < count; i++)
        {
            SpawnBullet(muzzle.position, baseRotation * Quaternion.Euler(0f, startAngle + step * i, 0f), damageMultiplier);
        }
    }

    private void SpawnBullet(Vector3 position, Quaternion rotation, float damageMultiplier, Gradient trailColor = null)
    {
        int damage = RollDamage(damageMultiplier, out bool isCritical); // 총알마다 치명타 판정
        Bullet bullet = BulletPool.For(BulletOwner.Player).Get();
        bullet.transform.SetPositionAndRotation(position, rotation);
        bullet.Initialize(damage, _rangedStats.BulletSpeed, _rangedStats.BulletLifetime, isCritical, trailColor);
        bullet.SetPiercing(_rangedStats.IsPiercing);
        OnLaunched?.Invoke(bullet);
        if (AnimatedMuzzle != null && _aim?.GetMuzzleBlocker(AnimatedMuzzle) is Collider blocker)
            bullet.ResolveContact(blocker);
    }

    private void SetReloading(bool value)
    {
        if (IsReloading == value) return;
        IsReloading = value;
        OnReloadStateChanged?.Invoke(value);
    }

    private void NotifyAmmo() => OnAmmoChanged?.Invoke(CurrentAmmo, _rangedStats.MagazineSize);
}
