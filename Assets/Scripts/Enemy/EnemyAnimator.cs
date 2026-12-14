using UnityEngine;

/// <summary>
/// 적 AI 상태 → Animator 연결 (모델 오브젝트에 붙임)
/// 공격 모션은 예고·회복 시간에 맞춰 재생 속도를 조절해 타격 프레임을 판정과 맞춘다
/// </summary>
[RequireComponent(typeof(Animator))]
public class EnemyAnimator : MonoBehaviour
{
    [Header("Animator 상태 이름")]
    [SerializeField] private string locomotionState = "Locomotion";
    [SerializeField] private string attackState = "Strike";
    [SerializeField] private string hitState = "Hit";
    [SerializeField] private string deathState = "Death";

    [Header("Animator 파라미터")]
    [SerializeField] private string speedParam = "Speed";
    [SerializeField] private string attackSpeedParam = "AttackSpeed";

    [Header("공격 타이밍")]
    [Tooltip("공격 클립 시작 → 타격 프레임까지 시간(초)")]
    [SerializeField] private float attackImpactTime = 0.6f;
    [Tooltip("공격 클립 전체 길이(초)")]
    [SerializeField] private float attackClipLength = 1.4f;

    [Header("사망")]
    [Tooltip("사망 모션 재생 후 풀 반환까지 시간(초)")]
    [SerializeField] private float deathDuration = 1.6f;

    [Header("전환")]
    [SerializeField] private float crossFade = 0.1f;
    [Tooltip("이동 속도 값 부드럽게 (초)")]
    [SerializeField] private float speedDamp = 0.1f;

    private Animator _animator;
    private EnemyController _controller;
    private EnemyHealth _health;
    private int _locomotionHash, _attackHash, _hitHash, _deathHash, _speedId, _attackSpeedId;

    public float DeathDuration => deathDuration;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _controller = GetComponentInParent<EnemyController>();
        _health = GetComponentInParent<EnemyHealth>();

        _locomotionHash = Animator.StringToHash(locomotionState);
        _attackHash = Animator.StringToHash(attackState);
        _hitHash = Animator.StringToHash(hitState);
        _deathHash = Animator.StringToHash(deathState);
        _speedId = Animator.StringToHash(speedParam);
        _attackSpeedId = Animator.StringToHash(attackSpeedParam);
    }

    private void OnEnable()
    {
        _controller.OnStateChanged += HandleStateChanged;
        _health.OnDamaged += HandleDamaged;
    }

    private void OnDisable()
    {
        _controller.OnStateChanged -= HandleStateChanged;
        _health.OnDamaged -= HandleDamaged;
    }

    private void Update()
    {
        // 이동 중일 때만 실제 속도로 대기↔추격 블렌드
        var state = _controller.CurrentState;
        float speed = state == EnemyController.State.Chase && _controller.Agent.enabled
            ? _controller.Agent.velocity.magnitude : 0f;
        _animator.SetFloat(_speedId, speed, speedDamp, Time.deltaTime);
    }

    private void HandleStateChanged(EnemyController.State state)
    {
        switch (state)
        {
            case EnemyController.State.Idle:
            case EnemyController.State.Chase:
                Play(_locomotionHash);
                break;

            case EnemyController.State.Windup:
                // 예고가 끝나는 순간 타격 프레임
                SetAttackSpeed(attackImpactTime, _controller.StateDuration);
                // 연속 공격이면 같은 상태끼리 블렌드가 안 되므로 처음부터 재생
                if (IsInState(_attackHash)) _animator.Play(_attackHash, 0, 0f);
                else Play(_attackHash);
                break;

            case EnemyController.State.Recover:
                // 남은 모션을 회복 시간 안에 끝냄
                SetAttackSpeed(attackClipLength - attackImpactTime, _controller.StateDuration);
                break;

            case EnemyController.State.Dead:
                _animator.SetFloat(_speedId, 0f);
                Play(_deathHash);
                break;
        }
    }

    // 이동 중 피격만 경직 모션 (공격 중엔 끊지 않음)
    private void HandleDamaged()
    {
        if (_health.CurrentHealth <= 0) return;
        var state = _controller.CurrentState;
        if (state == EnemyController.State.Idle || state == EnemyController.State.Chase)
            _animator.CrossFadeInFixedTime(_hitHash, crossFade, 0, 0f);
    }

    private void Play(int hash) => _animator.CrossFadeInFixedTime(hash, crossFade, 0);

    private bool IsInState(int hash) =>
        _animator.GetCurrentAnimatorStateInfo(0).shortNameHash == hash ||
        _animator.GetNextAnimatorStateInfo(0).shortNameHash == hash;

    private void SetAttackSpeed(float clipTime, float stateTime)
    {
        _animator.SetFloat(_attackSpeedId, stateTime > 0.01f ? clipTime / stateTime : 1f);
    }
}
