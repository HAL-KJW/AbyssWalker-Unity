using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

/// <summary>
/// 적 오브젝트 풀 (프리팹 종류별로 따로 관리)
/// </summary>
public class EnemyPool : MonoBehaviour
{
    public static EnemyPool Instance { get; private set; }

    [Header("풀 설정")]
    [SerializeField] private int defaultCapacity = 20;
    [SerializeField] private int maxSize = 100;

    private readonly Dictionary<EnemyController, ObjectPool<EnemyController>> _pools = new();
    private Transform _player;

    public int ActiveCount { get; private set; } // 현재 살아있는 적 수 (전체)
#if UNITY_EDITOR || DEBUG
    public event System.Action<EnemyController> Created; // 방의 미리보기 재질을 새 인스턴스에도 적용
#endif

    private void Awake() => Instance = this;

    private void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) _player = player.transform;
    }

    public EnemyController Spawn(EnemyController prefab, Vector3 position)
    {
        EnemyController enemy = GetPool(prefab).Get();
        enemy.Initialize(_player, position);
        ActiveCount++;
        return enemy;
    }

    public void Release(EnemyController enemy)
    {
        ActiveCount--;
        _pools[enemy.Prefab].Release(enemy);
    }

    private ObjectPool<EnemyController> GetPool(EnemyController prefab)
    {
        if (_pools.TryGetValue(prefab, out var pool)) return pool;

        pool = new ObjectPool<EnemyController>(
            createFunc: () =>
            {
                EnemyController enemy = Instantiate(prefab, transform);
                enemy.SetPool(this, prefab);
#if UNITY_EDITOR || DEBUG
                Created?.Invoke(enemy);
#endif
                return enemy;
            },
            actionOnGet: e => e.gameObject.SetActive(true),
            actionOnRelease: e => e.gameObject.SetActive(false),
            actionOnDestroy: e => Destroy(e.gameObject),
            defaultCapacity: defaultCapacity,
            maxSize: maxSize);

        _pools[prefab] = pool;
        return pool;
    }
}
