using UnityEngine;
using System;

/// <summary>
/// 플레이어 체력관리 클래스
/// PlayerStats에서 참조
/// </summary>
[RequireComponent(typeof(PlayerStats))]
public class PlayerHealth : MonoBehaviour, IDamageable, IDamageNotifier
{
    private PlayerStats _playerStats;
    private int _currentHealth;
    private bool _isDead;
    private float _invincibleUntil;

    [SerializeField] private float hitInvincibleTime = 0.5f; // 피격 후 무적 시간

    public bool IsInvincible => GodMode || Time.time < _invincibleUntil;
    public bool GodMode { get; set; } // 개발자 메뉴용. 런을 다시 시작해도 유지
    public event Action OnDamaged; // 피격 이펙트용
    public event Action<HitStrength> OnSurvivedHit; // 살아남은 피격의 모션과 둔화

    public event Action OnDeath; // 플레이어 사망 이벤트
    public event Action<int, int> OnHealthChanged; //  (현재HP, 최대HP) - UI용

    private void Awake()
    {
        _playerStats = GetComponent<PlayerStats>();
    }

    private void Start() => ResetRun();

    public void ResetRun()
    {
        _currentHealth = _playerStats.RuntimeData.MaxHealth;
        _isDead = false;
        _invincibleUntil = 0f;
        OnHealthChanged?.Invoke(_currentHealth, _playerStats.RuntimeData.MaxHealth); // UI 초기값
    }

    public void TakeDamage(int damage, bool isCritical = false, HitStrength strength = HitStrength.Light)
    {
        if (_isDead || IsInvincible || damage <= 0) return;
        _currentHealth -= damage;
        _currentHealth = Mathf.Max(_currentHealth, 0); // 체력이 0 아래로 내려가지 않도록

        Debug.Log($"[Player] HP: {_currentHealth}/{_playerStats.RuntimeData.MaxHealth}"); // 디버그 로그로 체력 상태 출력
        OnHealthChanged?.Invoke(_currentHealth, _playerStats.RuntimeData.MaxHealth); // 체력 변경 이벤트 호출
        OnDamaged?.Invoke();
        GrantInvincibility(hitInvincibleTime);

        if (_currentHealth > 0)
        {
            OnSurvivedHit?.Invoke(strength);
        }
        else
        {
            _isDead = true;
            OnDeath?.Invoke(); // 사망 이벤트 호출

            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetState(GameState.GameOver); // 게임 오버 상태로 전환
            }

            Debug.Log("[Player] 플레이어 사망");
        }
    }

    /// <summary>
    /// 일정 시간 무적 (회피, 피격 후). 더 긴 쪽 유지
    /// </summary>
    public void GrantInvincibility(float duration)
    {
        _invincibleUntil = Mathf.Max(_invincibleUntil, Time.time + duration);
    }

    /// <summary>
    /// 체력 회복 (업그레이드/ 아이템 용)
    /// </summary> 
    public void Heal(int amount)
    {
        if(_isDead) return;

        _currentHealth = Mathf.Min(_currentHealth + amount, _playerStats.RuntimeData.MaxHealth); // 체력이 최대 체력을 넘지 않도록
        OnHealthChanged?.Invoke(_currentHealth, _playerStats.RuntimeData.MaxHealth); // 체력 변경 이벤트 호출
    } 
}
