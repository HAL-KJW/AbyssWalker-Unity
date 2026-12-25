using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

/// <summary>
/// 전투방 흐름: 대기 → (입장) 문 잠금 → 웨이브 → 클리어 → 보상 표시 → 출구 열림
/// </summary>
public class RoomController : MonoBehaviour
{
    public enum State { Waiting, Combat, Cleared }

    [SerializeField] private RoomData data;

    [Header("방 구성 (씬/프리팹에서 배치)")]
    [SerializeField] private RoomDoor[] entranceDoors;
    [SerializeField] private RoomExit[] exits;
    [SerializeField] private Transform[] spawnPoints;
    [Tooltip("입장 시 플레이어 위치")]
    [SerializeField] private Transform playerSpawn;
    [Tooltip("클리어 시 켜지는 보상 오브젝트")]
    [SerializeField] private RewardPickup rewardPickup;

    [Header("소환 예고")]
    [SerializeField] private SpawnMarker spawnMarkerPrefab;

    private ObjectPool<SpawnMarker> _markerPool;
    private int _waveIndex = -1;
    private int _alive;          // 처치 대기 수 (소환 대기와 최종 보스 사망 연출 포함)
    private int _spawnPointCursor;
    private bool _hasReward = true;
    private bool _isFinal;

    public State CurrentState { get; private set; } = State.Waiting;
    public RoomExit[] Exits => exits;
    public Transform PlayerSpawn => playerSpawn;
    public bool HasBoss => data != null
        && Array.Exists(data.waves, w => Array.Exists(w.groups, g => g.prefab.Data.isBoss));

    public event Action OnRoomStarted;
    public event Action<int> OnWaveStarted; // 웨이브 번호(0부터)
    public event Action OnRoomCleared;

    private void Awake()
    {
        _markerPool = new ObjectPool<SpawnMarker>(
            () => Instantiate(spawnMarkerPrefab, transform),
            m => { },                                   // Play에서 활성화
            m => m.gameObject.SetActive(false),
            m => Destroy(m.gameObject),
            defaultCapacity: 8);

        if (rewardPickup != null) rewardPickup.gameObject.SetActive(false);
        foreach (RoomExit exit in exits) exit.Door.SetOpen(false);
    }

    public void Setup(RewardData reward, bool isFinal)
    {
        _isFinal = isFinal;
        _hasReward = !isFinal && reward != null;
        if (_hasReward) rewardPickup.SetReward(reward);
    }

    /// <summary>
    /// 플레이어 입장 시 호출
    /// </summary>
    public void Begin()
    {
        if (CurrentState != State.Waiting) return;
        CurrentState = State.Combat;
        SetDoors(entranceDoors, false);
        OnRoomStarted?.Invoke();
        StartNextWave();
    }

    private void StartNextWave()
    {
        _waveIndex++;
        if (data == null || _waveIndex >= data.waves.Length)
        {
            Clear();
            return;
        }

        OnWaveStarted?.Invoke(_waveIndex);
        StartCoroutine(SpawnWave(data.waves[_waveIndex]));
    }

    private IEnumerator SpawnWave(RoomData.Wave wave)
    {
        // 소환 대기 중인 적도 살아있는 것으로 셈 (다음 웨이브 조기 시작 방지)
        foreach (RoomData.SpawnGroup group in wave.groups) _alive += group.count;

        var stagger = new WaitForSeconds(data.spawnStagger);
        foreach (RoomData.SpawnGroup group in wave.groups)
        {
            for (int i = 0; i < group.count; i++)
            {
                StartCoroutine(SpawnWithWarning(group.prefab, NextSpawnPoint()));
                yield return stagger;
            }
        }
    }

    private IEnumerator SpawnWithWarning(EnemyController prefab, Vector3 position)
    {
        SpawnMarker marker = _markerPool.Get();
        marker.Play(position, data.spawnWarningTime);
        yield return new WaitForSeconds(data.spawnWarningTime);
        _markerPool.Release(marker);

        EnemyController enemy = EnemyPool.Instance.Spawn(prefab, position);
        // 최종 방은 보스가 풀로 돌아온 뒤에 클리어한다.
        if (_isFinal && enemy.Data.isBoss) enemy.OnDeathFinished += HandleEnemyDied;
        else enemy.OnDied += HandleEnemyDied;
    }

    private void HandleEnemyDied(EnemyController enemy)
    {
        Unsubscribe(enemy);
        _alive--;

        if (CurrentState != State.Combat) return;
        bool lastWave = _waveIndex >= data.waves.Length - 1;
        int threshold = lastWave ? 0 : data.waves[_waveIndex].nextWaveWhenRemaining;
        if (_alive <= threshold) StartNextWave();
    }

    // 방을 떠날 때 남은 적과 탄환을 보상 없이 정리한다.
    internal void EndCombat()
    {
        StopAllCoroutines();
        var pool = EnemyPool.Instance;
        foreach (var enemy in pool.GetComponentsInChildren<EnemyController>())
        {
            Unsubscribe(enemy);
            pool.Release(enemy);
        }
        BulletPool.ReturnAll();
    }

    /// <summary>개발자 메뉴용. 남은 웨이브를 건너뛰고 나와 있는 적을 모두 처치한다.</summary>
    public void KillAll()
    {
        StopAllCoroutines(); // 소환 대기 취소
        foreach (SpawnMarker marker in GetComponentsInChildren<SpawnMarker>()) _markerPool.Release(marker);
        _alive = 0;
        _waveIndex = data != null ? data.waves.Length - 1 : 0;
        bool wasCleared = CurrentState == State.Cleared; // 이미 깬 방에서는 따로 소환한 적만 남아 있다
        if (!wasCleared) CurrentState = State.Combat;

        foreach (EnemyController enemy in EnemyPool.Instance.GetComponentsInChildren<EnemyController>())
        {
            Unsubscribe(enemy);
            // 최종 보스는 원래처럼 사망 연출이 끝나야 클리어한다.
            if (_isFinal && !wasCleared && enemy.Data.isBoss)
            {
                _alive++;
                enemy.OnDeathFinished += HandleEnemyDied;
            }
            enemy.Kill();
        }

        if (!wasCleared) Clear();
    }

    private void Unsubscribe(EnemyController enemy)
    {
        enemy.OnDied -= HandleEnemyDied;
        enemy.OnDeathFinished -= HandleEnemyDied;
    }

    private void Clear()
    {
        if (_alive > 0) return; // 마지막 웨이브는 전멸해야 클리어
        CurrentState = State.Cleared;
        if (rewardPickup != null && _hasReward) rewardPickup.gameObject.SetActive(true);
        foreach (RoomExit exit in exits)
            if (exit.IsUsed) exit.Door.SetOpen(true);
        OnRoomCleared?.Invoke();
    }

    // 스폰 지점을 돌아가며 사용
    private Vector3 NextSpawnPoint()
    {
        Transform point = spawnPoints[_spawnPointCursor];
        _spawnPointCursor = (_spawnPointCursor + 1) % spawnPoints.Length;
        return point.position;
    }

    private static void SetDoors(RoomDoor[] doors, bool open)
    {
        foreach (RoomDoor door in doors)
            if (door != null) door.SetOpen(open);
    }
}
