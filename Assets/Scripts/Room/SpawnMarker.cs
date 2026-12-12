using UnityEngine;

/// <summary>
/// 적 소환 예고 원 (바닥). 시간이 지날수록 커지며 진해짐
/// </summary>
[RequireComponent(typeof(Renderer))]
public class SpawnMarker : MonoBehaviour
{
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    [SerializeField] private Color color = new Color(0.7f, 0.3f, 1f, 0.6f);
    [Tooltip("시작 크기 비율")]
    [SerializeField, Range(0f, 1f)] private float startScale = 0.3f;

    private Renderer _renderer;
    private MaterialPropertyBlock _block;
    private Vector3 _fullScale;
    private float _startTime, _duration;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
        _block = new MaterialPropertyBlock();
        _fullScale = transform.localScale;
    }

    public void Play(Vector3 position, float duration)
    {
        transform.position = position;
        _startTime = Time.time;
        _duration = Mathf.Max(0.01f, duration);
        gameObject.SetActive(true);
        Update();
    }

    private void Update()
    {
        float t = Mathf.Clamp01((Time.time - _startTime) / _duration);
        transform.localScale = _fullScale * Mathf.Lerp(startScale, 1f, t);
        Color c = color;
        c.a *= t;
        _block.SetColor(BaseColorId, c);
        _renderer.SetPropertyBlock(_block);
    }
}
