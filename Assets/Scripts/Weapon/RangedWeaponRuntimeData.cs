using UnityEngine;

/// <summary>
/// 원거리 무기 런타임 스탯
/// </summary>
public class RangedWeaponRuntimeData : WeaponRuntimeData
{
    public float BulletSpeed { get; private set; }
    public float BulletLifetime { get; private set; }
    public int BulletCount { get; private set; }
    public float SpreadAngle { get; private set; }
    public bool IsPiercing { get; private set; }
    public int MagazineSize { get; private set; }
    public float ReloadTime { get; private set; }

    public RangedWeaponRuntimeData(RangedWeaponData data) : base(data)
    {
        BulletSpeed = data.bulletSpeed;
        BulletLifetime = data.bulletLifetime;
        BulletCount = Mathf.Max(1, data.bulletCount);
        SpreadAngle = data.spreadAngle;
        IsPiercing = data.isPiercing;
        MagazineSize = Mathf.Max(1, data.magazineSize);
        ReloadTime = data.reloadTime;
    }

    public void AddBulletCount(int amount)
    {
        BulletCount = Mathf.Max(1, BulletCount + amount);
        NotifyChanged();
    }

    public void AddSpreadAngle(float amount)
    {
        SpreadAngle = Mathf.Clamp(SpreadAngle + amount, 0f, 60f);
        NotifyChanged();
    }

    public void SetPiercing(bool value)
    {
        IsPiercing = value;
        NotifyChanged();
    }

    public void AddMagazineSize(int amount)
    {
        MagazineSize = Mathf.Max(1, MagazineSize + amount);
        NotifyChanged();
    }

    /// <summary>
    /// 장전 속도 증가 (1.2 = 20% 빨라짐)
    /// </summary>
    public void MultiplyReloadSpeed(float multiplier)
    {
        ReloadTime = Mathf.Max(0.05f, ReloadTime / Mathf.Max(0.01f, multiplier));
        NotifyChanged();
    }
}
