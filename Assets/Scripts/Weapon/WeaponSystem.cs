using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// 무기 슬롯 관리 (총 1 + 근접 1 고정)
/// 공격 전달, 교체(쿨타임 + 교체 스킬), 장전
/// </summary>
[RequireComponent(typeof(PlayerStats))]
public class WeaponSystem : MonoBehaviour
{
    [Header("원거리 슬롯")]
    [FormerlySerializedAs("startingWeapon")]
    [SerializeField] private RangedWeapon rangedWeapon;
    [FormerlySerializedAs("startingWeaponData")]
    [SerializeField] private RangedWeaponData rangedWeaponData;

    [Header("근접 슬롯")]
    [SerializeField] private MeleeWeapon meleeWeapon;
    [SerializeField] private MeleeWeaponData meleeWeaponData;

    [Header("교체")]
    [SerializeField] private float swapCooldown = 5f; // 교체 스킬 남발 방지

    private PlayerStats _playerStats;
    private float _nextSwapTime;
    private bool _ignoreSwapCooldown;

    // 무기 종류별 런타임 스탯 (런 동안 강화 내역 유지)
    private readonly Dictionary<WeaponType, WeaponRuntimeData> _runtimeByType = new();

    public Weapon CurrentWeapon { get; private set; }
    public RangedWeapon Ranged => rangedWeapon;
    public MeleeWeapon Melee => meleeWeapon;
    public float SwapCooldown => swapCooldown;
    public bool IsSwapLocked { get; set; } // 회피 중 등 외부에서 교체 잠금
    public float SwapCooldownRemaining => Mathf.Max(0f, _nextSwapTime - Time.time);

    /// <summary>개발자 메뉴용. 켜면 남은 쿨타임도 바로 끝난다.</summary>
    public bool IgnoreSwapCooldown
    {
        get => _ignoreSwapCooldown;
        set
        {
            _ignoreSwapCooldown = value;
            if (value) _nextSwapTime = 0f;
        }
    }

    public event Action<Weapon> OnWeaponSwapped;

    private void Awake()
    {
        _playerStats = GetComponent<PlayerStats>();
    }

    private void Start()
    {
        if (CurrentWeapon == null) EquipDefault(); // 이미 다른 장비를 받았으면 그대로 둔다
    }

    // 강화로 바뀐 무기 수치를 버린다. 다음 장착 때 원본 데이터로 다시 만든다.
    public void ResetRun() => _runtimeByType.Clear();

    public void EquipDefault() => EquipPair(rangedWeaponData, meleeWeaponData);

    // 같은 슬롯을 다시 써서 HUD와 강화 구독을 유지한다.
    public void EquipPair(RangedWeaponData gun, MeleeWeaponData blade)
    {
        if (CurrentWeapon != null) CurrentWeapon.OnUnequip();
        _nextSwapTime = 0f;
        SetupWeapon(rangedWeapon, gun);
        SetupWeapon(meleeWeapon, blade);

        if (meleeWeapon != null) meleeWeapon.OnUnequip();
        Equip(rangedWeapon != null ? rangedWeapon : meleeWeapon, false);
    }

    public void TryAttack(bool isPressed)
    {
        if (!isPressed || CurrentWeapon == null) return;
        CurrentWeapon.TryAttack();
    }

    public bool TrySwap()
    {
        if (IsSwapLocked || Time.time < _nextSwapTime || CurrentWeapon == null) return false;

        Weapon next = CurrentWeapon == rangedWeapon ? meleeWeapon : rangedWeapon;
        if (next == null || next.Stats == null) return false;

        if (!_ignoreSwapCooldown) _nextSwapTime = Time.time + swapCooldown; // 교체 이벤트보다 먼저 설정 (UI가 쿨타임을 읽음)
        CurrentWeapon.OnUnequip();
        Equip(next, true);
        return true;
    }

    public void TryReload()
    {
        if (CurrentWeapon is RangedWeapon ranged) ranged.StartReload();
    }

    /// <summary>
    /// 강화 카드가 스탯을 바꿀 때 사용
    /// </summary>
    public WeaponRuntimeData GetRuntime(WeaponType type)
    {
        return _runtimeByType.TryGetValue(type, out WeaponRuntimeData runtime) ? runtime : null;
    }

    private void SetupWeapon(Weapon weapon, WeaponData data)
    {
        if (weapon == null || data == null) return;

        if (!_runtimeByType.TryGetValue(data.weaponType, out WeaponRuntimeData runtime))
        {
            runtime = data.CreateRuntime();
            _runtimeByType[data.weaponType] = runtime;
        }

        weapon.Initialize(runtime, transform, _playerStats.RuntimeData);
    }

    private void Equip(Weapon weapon, bool castSwapSkill)
    {
        if (weapon == null || weapon.Stats == null) return; // 데이터가 연결되지 않은 슬롯은 무시

        CurrentWeapon = weapon;
        weapon.OnEquip();

        if (weapon is RangedWeapon ranged) ranged.Refill(); // 총으로 바꾸면 탄창 즉시 충전

        SwapSkill skill = weapon.Data.swapSkill;
        if (castSwapSkill && skill != null)
        {
            skill.Execute(new SwapSkillContext(weapon, transform));
        }

        OnWeaponSwapped?.Invoke(weapon);
    }
}
