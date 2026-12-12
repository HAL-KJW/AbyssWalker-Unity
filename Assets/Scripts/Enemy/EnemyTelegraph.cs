using UnityEngine;

/// <summary>
/// 공격 예고 표시 (바닥의 빨간 사각형)
/// 적 정면 기준, 길이·폭은 공격 컴포넌트가 정함
/// 자식 Quad(바닥에 눕힘)에 붙임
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
