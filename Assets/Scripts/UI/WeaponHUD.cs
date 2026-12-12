using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 현재 무기 이름, 탄약, 장전 표시 (이벤트로만 갱신)
/// 근접 무기일 때는 탄약 숨김
/// </summary>
public class WeaponHUD : MonoBehaviour
{
    [SerializeField] private WeaponSystem weaponSystem;
    [SerializeField] private Text weaponNameText;
    [SerializeField] private Text ammoText;
    [SerializeField] private GameObject reloadingLabel;

    private RangedWeapon _ranged;

    private void OnEnable()
    {
        if (weaponSystem == null) return;
        _ranged = weaponSystem.Ranged;
        weaponSystem.OnWeaponSwapped += HandleSwapped;
        if (_ranged != null)
        {
            _ranged.OnAmmoChanged += HandleAmmo;
            _ranged.OnReloadStateChanged += HandleReload;
        }
        reloadingLabel.SetActive(false);
    }

    private void OnDisable()
    {
        if (weaponSystem == null) return;
        weaponSystem.OnWeaponSwapped -= HandleSwapped;
        if (_ranged != null)
        {
            _ranged.OnAmmoChanged -= HandleAmmo;
            _ranged.OnReloadStateChanged -= HandleReload;
        }
    }

    private void HandleSwapped(Weapon weapon)
    {
        weaponNameText.text = weapon.Data.weaponName;
        bool isRanged = weapon is RangedWeapon;
        ammoText.gameObject.SetActive(isRanged);
        reloadingLabel.SetActive(isRanged && _ranged.IsReloading);
    }

    private void HandleAmmo(int current, int max) => ammoText.text = $"{current} / {max}";

    private void HandleReload(bool isReloading) => reloadingLabel.SetActive(isReloading);
}
