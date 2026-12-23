using System;
using UnityEngine;

/// <summary>
/// 부서지는 장애물 (상자 등). 총알·근접 공격에 데미지
/// NavMeshObstacle(carve)을 달면 부서질 때 적 경로가 열림
/// </summary>
public class DestructibleObstacle : MonoBehaviour, IDamageable, IDamageNotifier
{
    [SerializeField, Min(1)] private int maxHealth = 1;
    [Tooltip("부서질 때 켤 오브젝트 (파편 등, 선택)")]
    [SerializeField] private GameObject brokenEffect;

    private int _health;

    public event Action OnDamaged;
    public event Action OnBroken;

    private void OnEnable() => _health = maxHealth;

    public void TakeDamage(int damage, bool isCritical = false, HitStrength strength = HitStrength.Light)
    {
        if (_health <= 0) return;
        _health -= damage;
        OnDamaged?.Invoke();
        if (_health > 0) return;

        if (brokenEffect != null)
        {
            brokenEffect.transform.SetParent(transform.parent, true);
            brokenEffect.SetActive(true);
        }
        OnBroken?.Invoke();
        gameObject.SetActive(false);
    }
}
