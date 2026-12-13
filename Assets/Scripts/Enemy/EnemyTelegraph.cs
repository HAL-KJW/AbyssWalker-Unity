using UnityEngine;

/// <summary>
/// 바닥 공격 예고. 직선은 Quad, 원형은 얇은 Cylinder 사용
/// </summary>
[RequireComponent(typeof(MeshRenderer))]
public class EnemyTelegraph : MonoBehaviour
{
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    [SerializeField] private Color color = new Color(1f, 0.15f, 0.1f, 0.5f);
    [Tooltip("시작 시 투명도 비율 (예고 끝으로 갈수록 진해짐)")]
    [SerializeField, Range(0f, 1f)] private float startAlpha = 0.2f;

    private MeshRenderer _renderer;
    private MaterialPropertyBlock _block;
    private float _startTime, _duration;

    private void Awake()
    {
        _renderer = GetComponent<MeshRenderer>();
        _block = new MaterialPropertyBlock();
        Hide();
    }

    public void Show(float length, float width, float duration)
    {
        transform.localScale = new Vector3(width, length, 1f); // 눕힌 Quad: Y축이 앞쪽
        Vector3 pos = transform.localPosition;
        transform.localPosition = new Vector3(0f, pos.y, length * 0.5f);
        StartWarning(duration);
    }

    public void ShowCircle(Vector3 center, float radius, float duration)
    {
        transform.localScale = new Vector3(radius * 2f, transform.localScale.y, radius * 2f);
        center.y = transform.position.y;
        transform.position = center;
        StartWarning(duration);
    }

    private void StartWarning(float duration)
    {
        _startTime = Time.time;
        _duration = Mathf.Max(0.01f, duration);
        _renderer.enabled = true;
        enabled = true;
    }

    public void Hide()
    {
        _renderer.enabled = false;
        enabled = false;
    }

    private void Update()
    {
        float t = Mathf.Clamp01((Time.time - _startTime) / _duration);
        Color c = color;
        c.a *= Mathf.Lerp(startAlpha, 1f, t);
        _block.SetColor(BaseColorId, c);
        _renderer.SetPropertyBlock(_block);
    }
}
