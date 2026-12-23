using UnityEngine;
using System;

/// <summary>
/// 적 체력 관리 클래스
/// </summary>
public class EnemyHealth : MonoBehaviour, IDamageable, IDamageNotifier
{
    private int _maxHealth;
    public int CurrentHealth { get; private set; }
    public int MaxHealth => _maxHealth;
    private bool _isDead;

    /// <summary>
    /// 사망 시 호출 되는 이벤트
    /// </summary>
    public event Action OnDeath;

    /// <summary>
    /// 피격 시 호출 (피격 이펙트용)
    /// </summary>
    public event Action OnDamaged;
    public event Action<int, int> OnHealthChanged; // (현재, 최대) - 체력바용

    /// <summary>
    /// 어떤 적이든 데미지를 받으면 호출 (위치, 데미지, 치명타) - 데미지 숫자용
    /// </summary>
    public static event Action<Vector3, int, bool> AnyDamaged;

    /// <summary>
    /// EnemyData의 maxHealth로 체력 초기화
    /// </summary>
    public void Initialize(int maxHealth)
    {
        _maxHealth = maxHealth;
        CurrentHealth = maxHealth;
        _isDead = false;
        OnHealthChanged?.Invoke(CurrentHealth, _maxHealth);
    }

    public void TakeDamage(int damage, bool isCritical = false, HitStrength strength = HitStrength.Light)
    {
        if (_isDead) return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - damage);

        OnDamaged?.Invoke();
        OnHealthChanged?.Invoke(CurrentHealth, _maxHealth);
        AnyDamaged?.Invoke(transform.position, damage, isCritical);

        if (CurrentHealth == 0)
        {
            _isDead = true;
            OnDeath?.Invoke();
        }
    }
}
