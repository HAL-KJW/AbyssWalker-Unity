using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 무기 교체(Q) 쿨타임 표시
/// 쿨타임 중에만 Update 실행
/// </summary>
public class SwapCooldownUI : MonoBehaviour
{
    [SerializeField] private WeaponSystem weaponSystem;
    [SerializeField] private Image cooldownFill; // 남은 쿨타임 비율
    [SerializeField] private Text label;

    [Tooltip("쿨타임이 없을 때 표시 문구")]
    [SerializeField] private string readyText = "Q READY";
    private int _shownTenths = -1; // 표시 중인 값 (0.1초 단위) - 바뀔 때만 문자열 생성

    private void Awake()
    {
        weaponSystem.OnWeaponSwapped += HandleSwapped;
        SetReady();
    }

    private void OnDestroy()
    {
        if (weaponSystem != null) weaponSystem.OnWeaponSwapped -= HandleSwapped;
    }

    private void HandleSwapped(Weapon _)
    {
        if (weaponSystem.SwapCooldownRemaining > 0f) enabled = true;
    }

    private void Update()
    {
        float remaining = weaponSystem.SwapCooldownRemaining;
        if (remaining <= 0f) { SetReady(); return; }

        cooldownFill.fillAmount = remaining / weaponSystem.SwapCooldown;
        int tenths = Mathf.CeilToInt(remaining * 10f);
        if (tenths == _shownTenths) return;
        _shownTenths = tenths;
        label.text = (tenths * 0.1f).ToString("0.0");
    }

    private void SetReady()
    {
        cooldownFill.fillAmount = 0f;
        label.text = readyText;
        _shownTenths = -1;
        enabled = false;
    }
}
