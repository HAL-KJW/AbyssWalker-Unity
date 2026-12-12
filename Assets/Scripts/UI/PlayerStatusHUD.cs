using UnityEngine;

/// <summary>
/// 플레이어 체력·스태미나 게이지 (이벤트로만 갱신)
/// </summary>
public class PlayerStatusHUD : MonoBehaviour
{
    [SerializeField] private PlayerHealth health;
    [SerializeField] private PlayerStamina stamina;
    [SerializeField] private BarUI healthBar;
    [SerializeField] private BarUI staminaBar;

    private void OnEnable()
    {
        if (health != null) health.OnHealthChanged += HandleHealth;
        if (stamina != null) stamina.OnStaminaChanged += staminaBar.SetValue;
    }

    private void OnDisable()
    {
        if (health != null) health.OnHealthChanged -= HandleHealth;
        if (stamina != null) stamina.OnStaminaChanged -= staminaBar.SetValue;
    }

    private void HandleHealth(int current, int max) => healthBar.SetValue(current, max);
}
