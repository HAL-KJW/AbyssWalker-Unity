using UnityEngine;

/// <summary>
/// 원거리 무기 데이터 (권총, 라이플, 샷건, 스나이퍼)
/// </summary>
[CreateAssetMenu(fileName = "NewRangedWeapon", menuName = "Weapon/Ranged Weapon Data")]
public class RangedWeaponData : WeaponData
{
    [Header("투사체")]
    public float bulletSpeed = 20f;
    public float bulletLifetime = 2f;
    public int bulletCount = 1;                     // 한 번에 발사하는 총알 수
    [Range(0f, 60f)] public float spreadAngle = 0f; // 퍼지는 각도 (0이면 직선)
    public bool isPiercing;

    [Header("탄창")]
    public int magazineSize = 8;
    public float reloadTime = 1f;

    public override WeaponSlot Slot => WeaponSlot.Ranged;

    public override WeaponRuntimeData CreateRuntime() => new RangedWeaponRuntimeData(this);
}
