using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 한 런 동안만 쓰는 플레이어 데이터(스탯, 체력, 스태미나, 강화, 무기 수치)를 초기화한다.
/// </summary>
[RequireComponent(typeof(PlayerStats), typeof(PlayerHealth), typeof(PlayerStamina))]
[RequireComponent(typeof(PlayerUpgrades), typeof(PlayerLoadout), typeof(PlayerDodge))]
[RequireComponent(typeof(InputReader), typeof(Rigidbody))]
public sealed class PlayerRun : MonoBehaviour
{
    private PlayerStats _stats;
    private PlayerHealth _health;
    private PlayerStamina _stamina;
    private PlayerUpgrades _upgrades;
    private PlayerDodge _dodge;
    private WeaponSystem _weapons;
    private Rigidbody _body;

    public PlayerLoadout Loadout { get; private set; }
    public InputReader Input { get; private set; }

    private void Awake()
    {
        _stats = GetComponent<PlayerStats>();
        _health = GetComponent<PlayerHealth>();
        _stamina = GetComponent<PlayerStamina>();
        _upgrades = GetComponent<PlayerUpgrades>();
        _dodge = GetComponent<PlayerDodge>();
        _weapons = GetComponent<WeaponSystem>();
        _body = GetComponent<Rigidbody>();
        Loadout = GetComponent<PlayerLoadout>();
        Input = GetComponent<InputReader>();
    }

    /// <summary>
    /// 새 런 시작. 영구 성장은 초기화한 수치 위에 다시 적용한다.
    /// </summary>
    public void Begin(WeaponLoadout loadout, IReadOnlyList<UpgradeData> permanentUpgrades)
    {
        CancelAction();
        _stats.ResetRun();
        _weapons.ResetRun();
        Loadout.Equip(loadout);
        _upgrades.ResetRun();
        _upgrades.ApplyPermanent(permanentUpgrades);
        ResetVitals(); // 최대치가 정해진 뒤에 채운다
    }

    /// <summary>체력과 스태미나를 채운다. 사망한 상태도 풀린다.</summary>
    public void ResetVitals()
    {
        _health.ResetRun();
        _stamina.ResetRun();
    }

    public void MoveTo(Transform spawn)
    {
        Loadout.CancelAction();
        _body.linearVelocity = Vector3.zero;
        _body.position = spawn.position;
        _body.rotation = spawn.rotation;
        transform.SetPositionAndRotation(spawn.position, spawn.rotation);
        Physics.SyncTransforms();
    }

    /// <summary>씬을 옮기기 전에 회피와 베기를 멈춘다.</summary>
    public void CancelAction()
    {
        _dodge.Cancel();
        Loadout.CancelAction();
    }
}
