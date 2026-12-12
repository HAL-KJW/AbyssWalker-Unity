using UnityEngine;

/// <summary>
/// 모든 무기 데이터의 공통 부분 (ScriptableObject)
/// 실제 에셋은 RangedWeaponData / MeleeWeaponData로 만든다
/// </summary>
public abstract class WeaponData : ScriptableObject
{
    [Header("기본 정보")]
    public string weaponName;
    public WeaponType weaponType;
    public DodgeType dodgeType;

    [Header("공통 전투 스탯")]
    public int damage = 10;
    [Tooltip("공격 간격(초). 작을수록 빠름")]
    public float attackInterval = 0.3f;
    [Tooltip("치명타 확률 (0~1)")]
    [Range(0f, 1f)] public float critChance = 0f;
    [Tooltip("치명타 데미지 배율")]
    public float critMultiplier = 2f;

    [Header("교체 스킬")]
    public SwapSkill swapSkill;

    public abstract WeaponSlot Slot { get; }

    /// <summary>
    /// 이 데이터로 런타임 스탯 사본 생성 (원본 SO는 수정하지 않음)
    /// </summary>
    public abstract WeaponRuntimeData CreateRuntime();
}
