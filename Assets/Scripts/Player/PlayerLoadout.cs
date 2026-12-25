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

    public event Action<WeaponLoadout> OnChanged;

    private void Awake() => _weapons = GetComponent<WeaponSystem>();

    /// <summary>
    /// 장비를 바꾼다. null이면 기본 무기로 되돌린다. 회피 중에는 바꾸지 않는다.
    /// </summary>
    public bool TryEquip(WeaponLoadout loadout)
    {
        if (loadout == Current || _weapons.IsSwapLocked) return false;

        if (_rig != null) _rig.Unequip();
        _rig = null;
        Current = loadout;
        if (loadout == null) _weapons.EquipDefault();
        else
        {
            _rig = Instantiate(loadout.rig, transform, false);
            _rig.Equip(_weapons, loadout);
        }
        OnChanged?.Invoke(loadout);
        return true;
    }

    /// <summary>방·씬 이동 전에 진행 중인 베기를 멈춘다.</summary>
    public void CancelAction()
    {
        if (_rig != null) _rig.CancelAction();
    }
}
