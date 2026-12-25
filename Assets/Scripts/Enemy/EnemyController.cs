using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// 적 AI 허브 (상태 머신)
/// 대기 → 추적 → 공격 예고 → 공격 → 회복 → 추적
/// 공격 내용은 EnemyAttackBase 하위 컴포넌트가 담당
/// </summary>
[RequireComponent(typeof(EnemyHealth))]
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyController : MonoBehaviour, IConveyable
{
    public enum State { Idle, Chase, Windup, Attack, Recover, Dead }

    [SerializeField] private EnemyData _enemyData;

    private EnemyHealth _health;
    private NavMeshAgent _agent;
    private EnemyAttackBase _attack;
    private EnemyPool _pool;
    private Transform _player;
    private Collider _collider;
    private EnemyAnimator _animator; // 없으면 사망 즉시 반환
    private Coroutine _releaseRoutine;

    private float _stateEndTime;
    private float _nextPathTime;

    public State CurrentState { get; private set; }
    public EnemyController Prefab { get; private set; } // 어느 풀로 돌아갈지
    public float StateDuration { get; private set; }    // 현재 상태의 예정 시간 (예고 길이 등)
    public NavMeshAgent Agent => _agent;
    public EnemyData Data => _enemyData;

    public event Action<EnemyController> OnDied;
    internal event Action<EnemyController> OnDeathFinished; // 사망 모션과 풀 반환 완료
    public event Action<State> OnStateChanged;   // 애니메이션 연동용
    public static event Action<EnemyHealth, string> OnBossSpawned;
    public static event Action<EnemyHealth> OnBossRemoved; // 풀 반환, 씬 이동

    /// <summary>개발자 메뉴용. 진행 중인 공격을 마친 뒤 제자리에 선다.</summary>
    public static bool IsAIPaused { get; set; }

    private void Awake()
    {
        _health = GetComponent<EnemyHealth>();
        _agent = GetComponent<NavMeshAgent>();
        _attack = GetComponent<EnemyAttackBase>();
        _collider = GetComponent<Collider>();
        _animator = GetComponentInChildren<EnemyAnimator>();
    }

    private void OnEnable() => _health.OnDeath += HandleDeath;
    private void OnDisable()
    {
        _health.OnDeath -= HandleDeath;
        if (_enemyData.isBoss) OnBossRemoved?.Invoke(_health);
    }

    public void SetPool(EnemyPool pool, EnemyController prefab)
    {
        _pool = pool;
        Prefab = prefab;
    }

    /// <summary>
    /// 스폰 시 초기화
    /// </summary>
    public void Initialize(Transform player, Vector3 position)
    {
        _player = player;
        _releaseRoutine = null;
        if (_collider != null) _collider.enabled = true;
        _agent.enabled = true;
        _agent.Warp(position);
        _agent.speed = _enemyData.moveSpeed;
        _agent.stoppingDistance = _enemyData.attackRange * 0.8f;
        _health.Initialize(_enemyData.maxHealth);
        _attack.SetDamage(_enemyData.attackDamage);
        ChangeState(State.Idle);
        if (_enemyData.isBoss) OnBossSpawned?.Invoke(_health, _enemyData.enemyName);
    }

    public void Kill() => _health.TakeDamage(_health.CurrentHealth);

    // 벽 밖으로 밀리지 않게 NavMesh 안에서만 움직인다.
    public void Carry(Vector3 velocity)
    {
        if (_agent.enabled && _agent.isOnNavMesh) _agent.Move(velocity * Time.fixedDeltaTime);
    }

    private void Update()
    {
        if (_player == null) return;

        switch (CurrentState)
        {
            case State.Idle:    UpdateIdle(); break;
            case State.Chase:   UpdateChase(); break;
            case State.Windup:  if (Time.time >= _stateEndTime) ChangeState(State.Attack); break;
            case State.Attack:  if (_attack.Tick(Time.deltaTime)) ChangeState(State.Recover); break;
            case State.Recover: if (Time.time >= _stateEndTime) ChangeState(State.Chase); break;
        }
    }

    private void UpdateIdle()
    {
        if (IsAIPaused) return;
        if (SqrDistanceToPlayer() <= _enemyData.detectRange * _enemyData.detectRange) ChangeState(State.Chase);
    }

    private void UpdateChase()
    {
        if (IsAIPaused)
        {
            ChangeState(State.Idle);
            return;
        }

        float sqrDist = SqrDistanceToPlayer();
        float range = _enemyData.attackRange;

        if (sqrDist <= range * range)
        {
            ChangeState(State.Windup);
            return;
        }

        // 경로 계산은 일정 간격으로만 (최적화)
        if (Time.time < _nextPathTime) return;
        _nextPathTime = Time.time + _enemyData.aiUpdateInterval;
        _agent.SetDestination(GetChaseDestination(sqrDist));
    }

    // 원거리형은 너무 가까우면 뒤로 물러남
    private Vector3 GetChaseDestination(float sqrDist)
    {
        float keep = _enemyData.keepDistance;
        if (keep <= 0f || sqrDist >= keep * keep) return _player.position;

        Vector3 away = transform.position - _player.position;
        away.y = 0f;
        return transform.position + away.normalized * keep;
    }

    private void ChangeState(State next)
    {
        CurrentState = next;
        StateDuration = 0f;

        switch (next)
        {
            case State.Chase:
                _agent.isStopped = false;
                _nextPathTime = 0f;
                break;

            case State.Windup:
                _agent.isStopped = true;
                _agent.ResetPath();
                FacePlayer(); // 예고 시작 시 방향 고정 (피할 수 있게)
                float duration = _attack.Prepare(_player, _enemyData.windupTime);
                _attack.BeginWindup(duration);
                _stateEndTime = Time.time + duration;
                StateDuration = duration;
                break;

            case State.Attack:
                _attack.Execute(_player);
                break;

            case State.Recover:
                _stateEndTime = Time.time + _enemyData.recoverTime;
                StateDuration = _enemyData.recoverTime;
                break;

            case State.Idle:
            case State.Dead:
                _agent.isStopped = true;
                _attack.Cancel();
                break;
        }

        OnStateChanged?.Invoke(next);
    }

    private void FacePlayer()
    {
        Vector3 dir = _player.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(dir);
    }

    private float SqrDistanceToPlayer()
    {
        Vector3 d = _player.position - transform.position;
        d.y = 0f;
        return d.sqrMagnitude;
    }

    // 판정은 즉시 끄고 사망 모션 뒤에 풀로 돌려보낸다.
    private void HandleDeath()
    {
        ChangeState(State.Dead);
        if (_collider != null) _collider.enabled = false; // 시체는 탄환·근접에 안 맞음
        _agent.enabled = false;                            // 다른 적 길막 방지
        OnDied?.Invoke(this);

        float delay = _animator != null ? _animator.DeathDuration : 0f;
        if (delay > 0f) _releaseRoutine = StartCoroutine(ReleaseAfter(delay));
        else Release();
    }

    private IEnumerator ReleaseAfter(float delay)
    {
        yield return new WaitForSeconds(delay);
        _releaseRoutine = null;
        Release();
    }

    private void Release()
    {
        if (_pool != null) _pool.Release(this);
        else gameObject.SetActive(false);
        OnDeathFinished?.Invoke(this);
    }
}
