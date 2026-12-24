using UnityEngine;

/// <summary>
/// 달리기: 이동 중 Shift를 누르면 속도 증가, 스태미나 지속 소모
/// 바닥나면 최소량이 찰 때까지 재시작 불가 (깜빡임 방지)
/// </summary>
[RequireComponent(typeof(PlayerStamina))]
public class PlayerSprint : MonoBehaviour
{
    [SerializeField] private float speedMultiplier = 1.6f;
    [SerializeField] private float staminaPerSecond = 20f;
    [SerializeField] private float minStaminaToStart = 15f; // 지친 뒤 다시 달리려면 필요한 양

    private PlayerStamina _stamina;
    private bool _exhausted;

    public bool IsSprinting { get; private set; }
    public float CurrentMultiplier => IsSprinting ? speedMultiplier : 1f;

    private void Awake() => _stamina = GetComponent<PlayerStamina>();

    /// <summary>
    /// 매 물리 프레임 호출, 적용할 속도 배율 반환
    /// </summary>
    public float Tick(bool wantSprint, bool isMoving, float deltaTime)
    {
        if (_exhausted && _stamina.Current >= minStaminaToStart) _exhausted = false;

        IsSprinting = wantSprint && isMoving && !_exhausted;
        if (!IsSprinting) return 1f;

        if (!_stamina.Drain(staminaPerSecond * deltaTime))
        {
            _exhausted = true;
            IsSprinting = false;
            return 1f;
        }
        return speedMultiplier;
    }
}
