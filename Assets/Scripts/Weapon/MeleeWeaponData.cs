using UnityEngine;

/// <summary>
/// 근접 무기 데이터 (단검, 카타나, 둔기, 너클)
/// </summary>
[CreateAssetMenu(fileName = "NewMeleeWeapon", menuName = "Weapon/Melee Weapon Data")]
public class MeleeWeaponData : WeaponData
{
    [Header("공격 범위")]
    public float attackRange = 1.5f;
    [Range(0f, 360f)] public float attackAngle = 90f; // 전방 부채꼴 각도

    [Header("스태미나")]
    public float staminaCost = 10f;

    public override WeaponSlot Slot => WeaponSlot.Melee;

    public override WeaponRuntimeData CreateRuntime() => new MeleeWeaponRuntimeData(this);
}
