using UnityEngine;

/// <summary>
/// 피격 시 번쩍이는 이펙트 (적·플레이어 공용)
/// blinkInterval > 0 이면 지속 시간 동안 깜빡임 (플레이어 무적 표시)
/// 머티리얼 복제 없이 MaterialPropertyBlock 사용
/// </summary>
public class HitFlash : MonoBehaviour
{
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

    [SerializeField] private Color flashColor = Color.white;
    [SerializeField] private float duration = 0.08f;
    [SerializeField] private float blinkInterval = 0f; // 0이면 한 번만 번쩍
    [Tooltip("번쩍일 렌더러 (비우면 자식 전부)")]
    [SerializeField] private Renderer[] targets;
    [Tooltip("텍스처 재질용 발광 세기 (0이면 사용 안 함, 재질의 Emission 켜야 함)")]
    [SerializeField] private float emissionIntensity = 0f;

    private IDamageNotifier _notifier;
    private Renderer[] _renderers;
    private MaterialPropertyBlock _block;
    private float _startTime;
    private bool _isFlashOn;

    private void Awake()
    {
        _notifier = GetComponent<IDamageNotifier>();
        _renderers = targets != null && targets.Length > 0 ? targets : GetComponentsInChildren<Renderer>();
        _block = new MaterialPropertyBlock();
        _block.SetColor(BaseColorId, flashColor);
        if (emissionIntensity > 0f) _block.SetColor(EmissionColorId, flashColor * emissionIntensity);
        if (_notifier != null) _notifier.OnDamaged += Flash;
        enabled = false; // 번쩍이는 동안만 Update 실행
    }

    private void OnDestroy()
    {
        if (_notifier != null) _notifier.OnDamaged -= Flash;
    }

    private void Flash()
    {
        _startTime = Time.time;
        SetFlash(true);
        enabled = true;
    }

    private void Update()
    {
        float elapsed = Time.time - _startTime;
        if (elapsed >= duration) { enabled = false; return; }
        if (blinkInterval > 0f) SetFlash(((int)(elapsed / blinkInterval) & 1) == 0);
    }

    // 끝나거나 풀로 돌아가면 원래 색으로 복구
    private void OnDisable() => SetFlash(false);

    private void SetFlash(bool on)
    {
        if (_isFlashOn == on) return;
        _isFlashOn = on;
        for (int i = 0; i < _renderers.Length; i++)
        {
            if (_renderers[i] is TrailRenderer) continue; // 트레일은 제외
            _renderers[i].SetPropertyBlock(on ? _block : null);
        }
    }
}
