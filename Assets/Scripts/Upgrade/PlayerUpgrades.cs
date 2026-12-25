using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 플레이어가 얻은 강화 목록 관리 (HUD 표시·저장 확장용)
/// </summary>
[RequireComponent(typeof(PlayerStats), typeof(PlayerHealth), typeof(WeaponSystem))]
public class PlayerUpgrades : MonoBehaviour
{
    private readonly Dictionary<UpgradeData, int> _stacks = new Dictionary<UpgradeData, int>();
    private readonly Dictionary<UpgradeSlot, UpgradeData> _slots = new Dictionary<UpgradeSlot, UpgradeData>();
    private readonly List<UpgradeData> _acquired = new List<UpgradeData>();

    private PlayerStats _stats;
    private PlayerHealth _health;
    private WeaponSystem _weapons;

    public IReadOnlyList<UpgradeData> Acquired => _acquired;
    public event Action<UpgradeData> OnAcquired;

    private void Awake()
    {
        _stats = GetComponent<PlayerStats>();
        _health = GetComponent<PlayerHealth>();
        _weapons = GetComponent<WeaponSystem>();
    }

    public int GetStack(UpgradeData upgrade) => _stacks.TryGetValue(upgrade, out int n) ? n : 0;

    public bool CanReceive(UpgradeData upgrade)
    {
        if (GetStack(upgrade) >= upgrade.maxStack) return false;
        if (upgrade.slot != UpgradeSlot.Passive && _slots.ContainsKey(upgrade.slot)) return false;
        if (upgrade.requiredWeapon != null && !HasWeapon(upgrade.requiredWeapon)) return false;
        return true;
    }

    /// <summary>런 강화 목록을 비운다. 바뀐 수치는 PlayerRun이 함께 초기화한다.</summary>
    public void ResetRun()
    {
        _stacks.Clear();
        _slots.Clear();
        _acquired.Clear();
    }

    /// <summary>영구 성장은 수치만 바꾸고 런 강화 목록과 슬롯에는 넣지 않는다.</summary>
    public void ApplyPermanent(IReadOnlyList<UpgradeData> upgrades)
    {
        foreach (UpgradeData upgrade in upgrades) Apply(upgrade);
    }

    private void Apply(UpgradeData upgrade) =>
        upgrade.Apply(new UpgradeContext(_stats.RuntimeData, _health, _weapons));

    public void Acquire(UpgradeData upgrade)
    {
        Apply(upgrade);

        _stacks[upgrade] = GetStack(upgrade) + 1;
        if (upgrade.slot != UpgradeSlot.Passive) _slots[upgrade.slot] = upgrade;
        _acquired.Add(upgrade);
        OnAcquired?.Invoke(upgrade);
    }

    private bool HasWeapon(WeaponData data)
    {
        return (_weapons.Ranged != null && _weapons.Ranged.Stats?.Data == data)
            || (_weapons.Melee != null && _weapons.Melee.Stats?.Data == data);
    }
}
