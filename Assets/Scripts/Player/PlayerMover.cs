using UnityEngine;

/// <summary>
/// 플레이어 이동을 담당하는 클래스
/// 물리 기반 이동(Rigidbody)
/// 월드 좌표 기준 이동
/// </summary>

[DefaultExecutionOrder(100)] // 이동·회피가 속도를 정한 뒤 바닥의 힘을 더한다
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(PlayerStats))]
[RequireComponent(typeof(PlayerHealth))]
public class PlayerMover : MonoBehaviour, IConveyable
{
    [Header("강한 피격 시 걷기·달리기 둔화")]
    [SerializeField, Min(0f)] private float heavyHitSlowDuration = 0.25f;
    [SerializeField, Range(0f, 1f), Tooltip("이동속도 감소 비율 (0.3 = 30% 감소)")]
    private float heavyHitSlowRatio = 0.3f;

    private Rigidbody _rigidbody;
    private PlayerStats _stats;
    private PlayerHealth _health;
    private float _slowUntil;
    private Vector3 _pendingCarry, _carry;

    // 물리 이동과 하체 모션에 같은 배율을 쓴다.
    public float HitSpeedMultiplier { get; private set; } = 1f;

    /// <summary>컨베이어가 미는 속도를 뺀, 스스로 움직이는 속도 (모션용)</summary>
    public Vector3 SelfVelocity => _rigidbody.linearVelocity - _carry;

    public void Carry(Vector3 velocity) => _pendingCarry += velocity;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _stats = GetComponent<PlayerStats>();
        _health = GetComponent<PlayerHealth>();
        InitializeRigidbody();
    }

    private void OnEnable() => _health.OnSurvivedHit += OnHit;

    private void OnDisable()
    {
        _health.OnSurvivedHit -= OnHit;
        _slowUntil = 0f;
        HitSpeedMultiplier = 1f;
    }

    // 걷기·회피·베기가 매번 속도를 새로 정하므로 더해도 쌓이지 않는다.
    private void FixedUpdate()
    {
        _carry = _pendingCarry;
        _pendingCarry = Vector3.zero;
        if (_carry != Vector3.zero) _rigidbody.linearVelocity += _carry;
    }

    private void OnHit(HitStrength strength)
    {
        if (strength == HitStrength.Heavy)
            _slowUntil = Time.time + heavyHitSlowDuration;
    }

    /// <summary>
    /// Rigidbody 설정 초기화
    /// 물리충돌시 캐릭터가 넘어지는것 방지하기위한 회전 고정
    /// </summary>
    private void InitializeRigidbody()
    {
        _rigidbody.freezeRotation = true;
    }

    /// <summary>
    /// 입력 캐릭터 이동
    /// </summary>
    /// <param name="worldDirection">월드 기준 이동 방향 (PlayerController가 카메라 기준으로 변환)</param>
    public void Move(Vector3 worldDirection, float speedMultiplier = 1f)
    {
        ApplyMovement(worldDirection, speedMultiplier);
    }


    /// <summary>
    /// velocity 방식: AddForce보다 반응성이 좋아 액션 게임에 적합합니다
    /// Y축(중력)은 유지하면서 XZ축만 이동에 사용
    /// </summary>
    private void ApplyMovement(Vector3 direction, float speedMultiplier)
    {
        HitSpeedMultiplier = Time.time < _slowUntil ? 1f - heavyHitSlowRatio : 1f;
        float speed = _stats.RuntimeData.MoveSpeed * speedMultiplier * HitSpeedMultiplier;
        SetPlanarVelocity(direction * speed);
    }

    public void SetPlanarVelocity(Vector3 velocity)
    {
        _rigidbody.linearVelocity = new Vector3(velocity.x, _rigidbody.linearVelocity.y, velocity.z);
    }
}
