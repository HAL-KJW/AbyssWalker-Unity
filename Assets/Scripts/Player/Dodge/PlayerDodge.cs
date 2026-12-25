using System;
using UnityEngine;

/// <summary>
/// 플레이어 회피 (대시/구르기)
/// 방식은 손에 든 무기가 결정, 수치는 DodgeData에서 읽음
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class PlayerDodge : MonoBehaviour
{
    [SerializeField] private DodgeData dashData;
    [SerializeField] private DodgeData rollData;

    private Rigidbody _rigidbody;
    private PlayerStamina _stamina;
    private PlayerHealth _health;
    private WeaponSystem _weaponSystem;

    private DodgeData _current;
    private Vector3 _direction;
    private float _endTime;
    private float _nextDodgeTime;

    public bool IsDodging => _current != null;

    public event Action<DodgeData> OnDodgeStarted;
    public event Action OnDodgeEnded;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _stamina = GetComponent<PlayerStamina>();
        _health = GetComponent<PlayerHealth>();
        _weaponSystem = GetComponent<WeaponSystem>();
        _rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic; // 고속 회피 시 벽 통과 방지
    }

    public DodgeData GetData(DodgeType type) => type == DodgeType.Dash ? dashData : rollData;

    public bool TryDodge(Vector3 direction, DodgeType type)
    {
        DodgeData data = GetData(type);
        if (IsDodging || data == null || Time.time < _nextDodgeTime) return false;
        if (_stamina != null && !_stamina.TryConsume(data.staminaCost)) return false;

        direction.y = 0f;
        _direction = direction.sqrMagnitude > 0.0001f ? direction.normalized : transform.forward;
        _current = data;
        _endTime = Time.time + data.duration;

        transform.rotation = Quaternion.LookRotation(_direction); // 회피 방향을 바라봄
        if (_health != null) _health.GrantInvincibility(data.invincibleTime);
        if (_weaponSystem != null) _weaponSystem.IsSwapLocked = true;

        OnDodgeStarted?.Invoke(data);
        return true;
    }

    private void FixedUpdate()
    {
        if (!IsDodging) return;

        if (Time.time >= _endTime)
        {
            EndDodge();
            return;
        }

        Vector3 velocity = _direction * _current.Speed;
        velocity.y = _rigidbody.linearVelocity.y; // 중력 유지
        _rigidbody.linearVelocity = velocity;
    }

    public void Cancel()
    {
        if (IsDodging) EndDodge();
    }

    private void EndDodge()
    {
        _nextDodgeTime = Time.time + _current.cooldown;
        _current = null;
        _rigidbody.linearVelocity = new Vector3(0f, _rigidbody.linearVelocity.y, 0f); // 미끄러짐 방지
        if (_weaponSystem != null) _weaponSystem.IsSwapLocked = false;
        OnDodgeEnded?.Invoke();
    }
}
