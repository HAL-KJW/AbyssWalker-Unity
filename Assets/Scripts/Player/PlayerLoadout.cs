using System;
using UnityEngine;

/// <summary>
/// 장비 묶음 장착·해제. 비어 있으면 WeaponSystem의 기본 무기(권총·단검)를 쓴다.
/// </summary>
[RequireComponent(typeof(WeaponSystem), typeof(PlayerCombatAnimator))]
public sealed class PlayerLoadout : MonoBehaviour
{
    private WeaponSystem _weapons;
    private WeaponTrial _rig;

    public WeaponLoadout Current { get; private set; }
    public event Action OnChanged;

    private void Awake() => _weapons = GetComponent<WeaponSystem>();

    /// <summary>
    /// 장비를 바꾸고 탄창을 채운다. null이면 기본 무기로 되돌린다.
    /// </summary>
    public void Equip(WeaponLoadout loadout)
    {
        if (loadout != Current)
        {
            if (_rig != null) _rig.Unequip();
            _rig = loadout != null ? Instantiate(loadout.rig, transform, false) : null;
            if (_rig != null) _rig.Bind(_weapons);
            Current = loadout;
        }
        if (loadout != null) _weapons.EquipPair(loadout.ranged, loadout.melee);
        else _weapons.EquipDefault();
        OnChanged?.Invoke();
    }

    /// <summary>회피 중이거나 이미 든 장비면 바꾸지 않는다.</summary>
    public bool TryEquip(WeaponLoadout loadout)
    {
        if (loadout == Current || _weapons.IsSwapLocked) return false;
        Equip(loadout);
        return true;
    }

    /// <summary>방·씬 이동 전에 진행 중인 베기를 멈춘다.</summary>
    public void CancelAction()
    {
        if (_rig != null) _rig.CancelAction();
    }
}
