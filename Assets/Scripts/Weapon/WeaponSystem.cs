using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 보유 무기 / 현재 장착 무기를 관리
/// 카드 시스템은 GetWeaponRuntime / HasWeapon 통해 무기 스탯 접근
/// </summary>
[RequireComponent(typeof(PlayerStats))]
public class WeaponSystem : MonoBehaviour
{
    [Header("초기 무기 설정")]
    [SerializeField] private Weapon startingWeapon;
    [SerializeField] private WeaponData startingWeaponData;

    private PlayerStats _playerStats;
    private Weapon _currentWeapon;

    // 보유한 모든 무기의 런타임 데이터
    private readonly Dictionary<WeaponType, WeaponRuntimeData> _ownedWeapons
        = new Dictionary<WeaponType, WeaponRuntimeData>();

    private void Awake()
    {
        _playerStats = GetComponent<PlayerStats>();
    }

    private void Start()
    {
        if (startingWeapon != null && startingWeaponData != null)
        {
            EquipWeapon(startingWeapon, startingWeaponData);
        }
    }

    public void TryFire(bool isFirePressed)
    {
        if (!isFirePressed || _currentWeapon == null) return;
        _currentWeapon.TryFire();
    }

    /// <summary>
    /// 무기 장착 (상점에서 새 무기 구매시에도 사용)
    /// </summary>
    public void EquipWeapon(Weapon weapon, WeaponData data)
    {
        _currentWeapon = weapon;

        // 처음 보는 무기면 런타임 사본 생성
        if (!_ownedWeapons.TryGetValue(data.weaponType, out var runtime))
        {
            runtime = new WeaponRuntimeData();
            runtime.Initialize(data);
            _ownedWeapons[data.weaponType] = runtime;
        }

        _currentWeapon.Initialize(runtime, _playerStats.RuntimeData);
    }

    public bool HasWeapon(WeaponType type) => _ownedWeapons.ContainsKey(type);

    public WeaponRuntimeData GetWeaponRuntime(WeaponType type)
    {
        _ownedWeapons.TryGetValue(type, out var rt);
        return rt;
    }

    public Weapon GetCurrentWeapon() => _currentWeapon;
}