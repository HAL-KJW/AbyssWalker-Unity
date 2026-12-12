using System;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

/// <summary>
/// 테스트용 적 스포너 (방 시스템 전까지 사용)
/// 플레이어 주변 NavMesh 위에 일정 간격으로 스폰, 종류는 가중치로 섞음
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    [Serializable]
    public class SpawnEntry
    {
        public EnemyController prefab;
        [Tooltip("스폰 비율 (클수록 자주 나옴)")]
        [Min(0f)] public float weight = 1f;
    }

    [Header("스폰 목록")]
    [SerializeField] private SpawnEntry[] entries;

    [Header("스폰 설정")]
    [SerializeField] private float spawnInterval = 2f;   // 스폰 간격
    [SerializeField] private float spawnRadius = 15f;    // 플레이어로부터 최대 거리
    [SerializeField] private float minSpawnRadius = 10f; // 플레이어로부터 최소 거리
    [SerializeField] private int maxEnemyCount = 10;     // 동시에 살아있을 수 있는 최대 적 수
    [Tooltip("NavMesh 위 위치 찾는 반경")]
    [SerializeField] private float navSampleRadius = 2f;

    [Header("난이도")]
    [SerializeField] private float difficultyInterval = 30f;  // 난이도 상승 간격
    [SerializeField] private float spawnRateIncrease = 0.1f;  // 스폰 간격 감소량
    [SerializeField] private float minSpawnInterval = 0.3f;

    private Transform _playerTransform;
    private float _spawnTimer;
    private float _difficultyTimer;
    private float _totalWeight;

    private void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) _playerTransform = player.transform;
        else Debug.LogError("Player(Tag)를 찾을 수 없습니다.");

        _totalWeight = 0f;
        foreach (SpawnEntry entry in entries)
            if (entry.prefab != null) _totalWeight += entry.weight;
    }

    private void Update()
    {
        if (_playerTransform == null || EnemyPool.Instance == null || _totalWeight <= 0f) return;

        UpdateDifficulty();
        UpdateSpawn();
    }

    // 시간이 지날수록 스폰 간격 감소
    private void UpdateDifficulty()
    {
        _difficultyTimer += Time.deltaTime;
        if (_difficultyTimer < difficultyInterval) return;
        _difficultyTimer = 0f;
        spawnInterval = Mathf.Max(minSpawnInterval, spawnInterval - spawnRateIncrease);
    }

    private void UpdateSpawn()
    {
        _spawnTimer += Time.deltaTime;
        if (_spawnTimer < spawnInterval) return;
        _spawnTimer = 0f;
        if (EnemyPool.Instance.ActiveCount >= maxEnemyCount) return; // 최대 수 도달 시 스폰 안 함

        if (TryGetSpawnPosition(out Vector3 position))
            EnemyPool.Instance.Spawn(PickPrefab(), position);
    }

    // 가중치 랜덤
    private EnemyController PickPrefab()
    {
        float roll = Random.value * _totalWeight;
        foreach (SpawnEntry entry in entries)
        {
            if (entry.prefab == null) continue;
            roll -= entry.weight;
            if (roll <= 0f) return entry.prefab;
        }
        return entries[entries.Length - 1].prefab;
    }

    // 플레이어 주변 링 안의 NavMesh 위 위치
    private bool TryGetSpawnPosition(out Vector3 position)
    {
        Vector2 dir = Random.insideUnitCircle.normalized;
        float distance = Random.Range(minSpawnRadius, spawnRadius);
        Vector3 raw = _playerTransform.position + new Vector3(dir.x, 0f, dir.y) * distance;

        if (NavMesh.SamplePosition(raw, out NavMeshHit hit, navSampleRadius, NavMesh.AllAreas))
        {
            position = hit.position;
            return true;
        }
        position = default;
        return false;
    }
}
