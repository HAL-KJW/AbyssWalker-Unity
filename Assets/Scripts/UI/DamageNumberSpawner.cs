using UnityEngine;
using UnityEngine.Pool;

/// <summary>
/// 적 피격 시 데미지 숫자 팝업 (HUD 캔버스, 풀링)
/// </summary>
public class DamageNumberSpawner : MonoBehaviour
{
    [SerializeField] private DamageNumber prefab;
    [Tooltip("적 중심 기준 표시 높이")]
    [SerializeField] private float heightOffset = 1.2f;
    [SerializeField] private int defaultCapacity = 20;

    private ObjectPool<DamageNumber> _pool;
    private Camera _camera;

    private void Awake()
    {
        _camera = Camera.main;
        _pool = new ObjectPool<DamageNumber>(
            () => { var n = Instantiate(prefab, transform); n.SetPool(this); return n; },
            n => n.gameObject.SetActive(true),
            n => n.gameObject.SetActive(false),
            n => Destroy(n.gameObject),
            defaultCapacity: defaultCapacity);
    }

    private void OnEnable() => EnemyHealth.AnyDamaged += Spawn;
    private void OnDisable() => EnemyHealth.AnyDamaged -= Spawn;

    private void Spawn(Vector3 worldPosition, int damage, bool isCritical)
    {
        if (_camera == null) return;
        Vector3 screen = _camera.WorldToScreenPoint(worldPosition + Vector3.up * heightOffset);
        if (screen.z < 0f) return; // 카메라 뒤
        _pool.Get().Play(screen, damage, isCritical);
    }

    public void Release(DamageNumber number) => _pool.Release(number);
}
