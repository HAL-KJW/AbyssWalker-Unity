using UnityEngine;
using UnityEngine.Pool;

/// <summary>
/// 싱글톤 패턴 + 오브젝트 풀링 시스템
/// 총알 오브젝트 풀링 시스템을 관리하는 클래스
/// </summary>

public enum BulletOwner { Player, Enemy }

public class BulletPool : MonoBehaviour
{
    // 소유자별 풀 (플레이어 탄 / 적 탄)
    private static readonly BulletPool[] Pools = new BulletPool[2];
    public static BulletPool For(BulletOwner owner) => Pools[(int)owner];

#if UNITY_EDITOR || DEBUG
    // 비교 중에 새로 만들어진 탄에도 선택한 재질을 적용한다.
    public event System.Action<Bullet> Created;
#endif

    private ObjectPool<Bullet> _pool;

    [Header("풀 설정")]
    [SerializeField] private BulletOwner owner = BulletOwner.Player;
    [SerializeField] private Bullet _bulletPrefab;
    [SerializeField] private int defaultCapacity = 20;
    [SerializeField] private int maxSize = 50;

    private void Awake()
    {
        Pools[(int)owner] = this;

        _pool = new ObjectPool<Bullet>(
            createFunc: CreateBullet,
            actionOnGet: OnGetBullet,
            actionOnRelease: OnReleaseBullet,
            actionOnDestroy: OnDestroyBullet,
            defaultCapacity: defaultCapacity,
            maxSize: maxSize
        );
    }

    /// <summary>
    /// 날아가는 탄환을 모두 정리 (방·씬 이동)
    /// </summary>
    public static void ReturnAll()
    {
        foreach (BulletPool pool in Pools)
        {
            if (pool == null) continue;
            foreach (Bullet bullet in pool.GetComponentsInChildren<Bullet>()) bullet.ReturnToPool();
        }
    }

    /// <summary>
    /// 풀에서 총알을 꺼냄
    /// </summary>
    public Bullet Get()
    {
        return _pool.Get();
    }

    /// <summary>
    /// 총알을 풀에 반환(Destroy 대신)
    /// </summary>
    public void Release(Bullet bullet)
    {
        _pool.Release(bullet);
    }

    /// <summary>
    /// 총알을 풀에 반환
    /// </summary>
    private Bullet CreateBullet()
    {
        Bullet bullet = Instantiate(_bulletPrefab, transform); // 씬을 옮겨도 풀과 함께 남는다
        bullet.SetPool(this);
#if UNITY_EDITOR || DEBUG
        Created?.Invoke(bullet);
#endif
        return bullet;
    }

    private void OnGetBullet(Bullet bullet)
    {
        bullet.gameObject.SetActive(true);
    }

    private void OnReleaseBullet(Bullet bullet)
    {
        bullet.gameObject.SetActive(false);
    }

    private void OnDestroyBullet(Bullet bullet)
    {
        Destroy(bullet.gameObject);
    }
}
