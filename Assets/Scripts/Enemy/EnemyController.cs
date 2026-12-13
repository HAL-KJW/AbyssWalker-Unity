using System;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// 적 AI 허브 (상태 머신)
/// 대기 → 추적 → 공격 예고 → 공격 → 회복 → 추적
/// 공격 내용은 EnemyAttackBase 하위 컴포넌트가 담당
/// </summary>
[RequireComponent(typeof(EnemyHealth))]
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyController : MonoBehaviour
{
    public enum State { Idle, Chase, Windup, Attack, Recover, Dead }

    [SerializeField] private EnemyData _enemyData;

    private EnemyHealth _health;
    private NavMeshAgent _agent;
    private EnemyAttackBase _attack;
    private EnemyPool _pool;
    private Transform _player;

    private float _stateEndTime;
    private float _nextPathTime;

    public State CurrentState { get; private set; }
    public EnemyController Prefab { get; private set; } // 어느 풀로 돌아갈지

    public event Action<EnemyController> OnDied; // 방 진행 체크용
    public static event Action<EnemyHealth, string> OnBossSpawned;

    private void Awake()
    {
        _health = GetComponent<EnemyHealth>();
        _agent = GetComponent<NavMeshAgent>();
        _attack = GetComponent<EnemyAttackBase>();
    }

    private void OnEnable() => _health.OnDeath += HandleDeath;
    private void OnDisable() => _health.OnDeath -= HandleDeath;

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
        _agent.Warp(position);
        _agent.speed = _enemyData.moveSpeed;
        _agent.stoppingDistance = _enemyData.attackRange * 0.8f;
        _health.Initialize(_enemyData.maxHealth);
        _attack.SetDamage(_enemyData.attackDamage);
        ChangeState(State.Idle);
        if (_enemyData.isBoss) OnBossSpawned?.Invoke(_health, _enemyData.enemyName);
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
        if (SqrDistanceToPlayer() <= _enemyData.detectRange * _enemyData.detectRange) ChangeState(State.Chase);
    }

    private void UpdateChase()
    {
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
                break;

            case State.Attack:
                _attack.Execute(_player);
                break;

            case State.Recover:
                _stateEndTime = Time.time + _enemyData.recoverTime;
                break;

            case State.Idle:
            case State.Dead:
                _agent.isStopped = true;
                _attack.Cancel();
                break;
        }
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

    private void HandleDeath()
    {
        ChangeState(State.Dead);
        OnDied?.Invoke(this);
        if (_pool != null) _pool.Release(this);
        else gameObject.SetActive(false);
    }
}
