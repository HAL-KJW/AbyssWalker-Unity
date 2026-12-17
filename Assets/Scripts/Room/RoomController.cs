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
        // 최종 방은 보스가 풀로 돌아온 뒤에 시간을 멈춘다.
        if (_isFinal && enemy.Data.isBoss) enemy.OnDeathFinished += HandleEnemyDied;
        else enemy.OnDied += HandleEnemyDied;
    }

    private void HandleEnemyDied(EnemyController enemy)
    {
        enemy.OnDied -= HandleEnemyDied;
        enemy.OnDeathFinished -= HandleEnemyDied;
        _alive--;

        if (CurrentState != State.Combat) return;
        bool lastWave = _waveIndex >= data.waves.Length - 1;
        int threshold = lastWave ? 0 : data.waves[_waveIndex].nextWaveWhenRemaining;
        if (_alive <= threshold) StartNextWave();
    }

    // 강제 이동 시 처치 보상이나 다음 웨이브를 발생시키지 않는다.
    internal void CancelCombatForTest()
    {
        StopAllCoroutines();
        var pool = EnemyPool.Instance;
        foreach (var enemy in pool.GetComponentsInChildren<EnemyController>())
        {
            enemy.OnDied -= HandleEnemyDied;
            enemy.OnDeathFinished -= HandleEnemyDied;
            pool.Release(enemy);
        }
        foreach (var bullet in FindObjectsByType<Bullet>())
            bullet.ReturnToPool();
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
