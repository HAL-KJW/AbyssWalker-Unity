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

    private const int CachedCount = 1000;
    private static readonly string[] Cache = new string[CachedCount]; // 숫자 문자열 재사용

    private Text _text;
    private Color _baseColor;
    private DamageNumberSpawner _spawner;
    private Vector3 _startPosition;
    private float _startTime;

    private void Awake()
    {
        _text = GetComponent<Text>();
        _baseColor = _text.color;
    }

    public void SetPool(DamageNumberSpawner spawner) => _spawner = spawner;

    public void Play(Vector3 screenPosition, int damage)
    {
        _startPosition = screenPosition + Vector3.right * Random.Range(-randomSpread, randomSpread);
        _startTime = Time.time;
        _text.text = ToText(damage);
        Update();
    }

    private void Update()
    {
        float t = (Time.time - _startTime) / duration;
        if (t >= 1f) { _spawner.Release(this); return; }

        transform.position = _startPosition + Vector3.up * (riseDistance * t);
        Color c = _baseColor;
        c.a *= 1f - t * t; // 끝에서 빠르게 사라짐
        _text.color = c;
    }

    private static string ToText(int value)
    {
        if (value < 0 || value >= CachedCount) return value.ToString();
        return Cache[value] ??= value.ToString();
    }
}
