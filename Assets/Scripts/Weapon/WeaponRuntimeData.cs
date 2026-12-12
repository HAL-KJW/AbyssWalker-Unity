using System;
using UnityEngine;

/// <summary>
/// 무기 런타임 스탯 (강화 카드로 바뀌는 값)
/// 런 동안 유지되고, 사망하면 새로 만든다
/// </summary>
public class WeaponRuntimeData
{
    public WeaponData Data { get; }
    public int Damage { get; private set; }
    public float AttackInterval { get; private set; }

    public event Action OnStatsChanged; // UI 갱신 등에 사용

    public WeaponRuntimeData(WeaponData data)
    {
        Data = data;
        Damage = data.damage;
        AttackInterval = data.attackInterval;
    }

    public void AddDamage(int amount)
    {
        Damage = Mathf.Max(0, Damage + amount);
        NotifyChanged();
    }

    /// <summary>
    /// 공격 속도 증가 (1.2 = 20% 빨라짐)
    /// </summary>
    public void MultiplyAttackSpeed(float multiplier)
    {
        AttackInterval = Mathf.Max(0.01f, AttackInterval / Mathf.Max(0.01f, multiplier));
        NotifyChanged();
    }

    protected void NotifyChanged() => OnStatsChanged?.Invoke();
}
