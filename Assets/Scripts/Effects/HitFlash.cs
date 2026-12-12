using UnityEngine;

/// <summary>
/// 피격 시 잠깐 하얗게 번쩍이는 이펙트
/// 머티리얼 복제 없이 MaterialPropertyBlock 사용
/// </summary>
[RequireComponent(typeof(EnemyHealth))]
public class HitFlash : MonoBehaviour
{
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    [SerializeField] private Color flashColor = Color.white;
    [SerializeField] private float duration = 0.08f;

    private EnemyHealth _health;
    private Renderer[] _renderers;
    private MaterialPropertyBlock _block;
    private float _endTime;

    private void Awake()
    {
        _health = GetComponent<EnemyHealth>();
        _renderers = GetComponentsInChildren<Renderer>();
        _block = new MaterialPropertyBlock();
        _block.SetColor(BaseColorId, flashColor);
        _health.OnDamaged += Flash;
        enabled = false; // 번쩍이는 동안만 Update 실행
    }

    private void OnDestroy() => _health.OnDamaged -= Flash;

    private void Flash()
    {
        _endTime = Time.time + duration;
        for (int i = 0; i < _renderers.Length; i++) _renderers[i].SetPropertyBlock(_block);
        enabled = true;
    }

    private void Update()
    {
        if (Time.time >= _endTime) enabled = false;
    }

    // 끝나거나 풀로 돌아가면 원래 색으로 복구
    private void OnDisable()
    {
        for (int i = 0; i < _renderers.Length; i++) _renderers[i].SetPropertyBlock(null);
    }
}
