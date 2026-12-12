using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 데미지 숫자 하나 (위로 뜨며 사라짐)
/// </summary>
[RequireComponent(typeof(Text))]
public class DamageNumber : MonoBehaviour
{
    [SerializeField] private float duration = 0.6f;
    [Tooltip("떠오르는 거리(픽셀)")]
    [SerializeField] private float riseDistance = 60f;
    [Tooltip("좌우 랜덤 흩어짐(픽셀)")]
    [SerializeField] private float randomSpread = 20f;

    [Header("치명타")]
    [SerializeField] private Color critColor = new Color(1f, 0.3f, 0.2f);
    [Tooltip("치명타 글자 크기 배율")]
    [SerializeField] private float critScale = 1.5f;

    private const int CachedCount = 1000;
    private static readonly string[] Cache = new string[CachedCount]; // 숫자 문자열 재사용

    private Text _text;
    private Color _baseColor;
    private Color _color; // 이번 표시 색
    private DamageNumberSpawner _spawner;
    private Vector3 _startPosition;
    private float _startTime;

    private void Awake()
    {
        _text = GetComponent<Text>();
        _baseColor = _text.color;
    }

    public void SetPool(DamageNumberSpawner spawner) => _spawner = spawner;

    public void Play(Vector3 screenPosition, int damage, bool isCritical)
    {
        _startPosition = screenPosition + Vector3.right * Random.Range(-randomSpread, randomSpread);
        _startTime = Time.time;
        _text.text = ToText(damage);
        _color = isCritical ? critColor : _baseColor;
        transform.localScale = Vector3.one * (isCritical ? critScale : 1f);
        Update();
    }

    private void Update()
    {
        float t = (Time.time - _startTime) / duration;
        if (t >= 1f) { _spawner.Release(this); return; }

        transform.position = _startPosition + Vector3.up * (riseDistance * t);
        Color c = _color;
        c.a *= 1f - t * t; // 끝에서 빠르게 사라짐
        _text.color = c;
    }

    private static string ToText(int value)
    {
        if (value < 0 || value >= CachedCount) return value.ToString();
        return Cache[value] ??= value.ToString();
    }
}
