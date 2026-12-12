using System;
using UnityEngine;

/// <summary>
/// 무기의 실시간 스탯
/// 카드/업그레이드는 이 값을 변경
/// </summary>
public class WeaponRuntimeData
{
    public int Damage { get; private set; }
    public float FireRate { get; private set; }
    public float BulletSpeed { get; private set; }
    public float BulletLifetime { get; private set; }
    public int BulletCount { get; private set; }
    public float SpreadAngle { get; private set; }
    public bool IsPiercing { get; private set; }

    public event Action OnStatsChanged; // 스탯 변경 시 호출되는 이벤트

    public void Initialize(WeaponData data)
    {
        Damage = data.damage;
        FireRate = data.fireRate;
        BulletSpeed = data.bulletSpeed;
        BulletLifetime = data.bulletLifetime;
        BulletCount = Mathf.Max(1, data.bulletCount); // 최소 1발
        SpreadAngle = data.spreadAngle;
        IsPiercing = false; // 기본값은 관통 없음
    }

    public void AddDamage(int amount)
    {
        Damage = Mathf.Max(0, Damage + amount);
        OnStatsChanged?.Invoke();
    }

    /// <summary>
    /// 공격속도 배율(1.2 = 20% 빠르게). 내부적으로 쿨다운을 줄임
    /// </summary>
    public void IncreaseAttackSpeed(float multiplier)
    {
        FireRate = Mathf.Max(0.01f, FireRate / Mathf.Max(0.01f, multiplier));
        OnStatsChanged?.Invoke();
    }

    public void AddBulletCount(int amount)
    {
        BulletCount = Mathf.Max(1, BulletCount + amount);
        OnStatsChanged?.Invoke();
    }

    public void AddSpreadAngle(float amount)
    {
        SpreadAngle = Mathf.Clamp(SpreadAngle + amount, 0f, 60f);
        OnStatsChanged?.Invoke();
    }

    public void SetPiercing(bool value)
    {
        IsPiercing = value;
        OnStatsChanged?.Invoke();
    }
}