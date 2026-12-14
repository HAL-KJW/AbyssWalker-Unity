using UnityEngine;

/// <summary>
/// 적 월드 체력바 (적 프리팹 안의 자식 오브젝트)
/// 깎인 부분은 잠깐 하얗게 남았다가 줄어듦
/// 체력 변경 이벤트로만 갱신, 연출 중·표시 중에만 Update
/// </summary>
public class EnemyHealthBar : MonoBehaviour
{
    [SerializeField] private EnemyHealth health;
    [Tooltip("표시 전체 (숨김/표시 대상)")]
    [SerializeField] private GameObject visual;
    [SerializeField] private Transform fill;      // 현재 체력
    [SerializeField] private Transform delayFill; // 하얗게 남는 부분

    [Header("위치")]
    [Tooltip("적 중심 기준 월드 오프셋 (발밑 = Y 음수)")]
    [SerializeField] private Vector3 worldOffset = new Vector3(0f, -0.9f, 0f);
    [Tooltip("몸에 가리지 않게 카메라 쪽으로 당기는 거리")]
    [SerializeField] private float towardCamera = 0.7f;

    [Header("표시")]
    [Tooltip("맞은 뒤 이 시간(초) 지나면 숨김. 0이면 항상 표시")]
    [SerializeField] private float hideDelay = 3f;
    [Tooltip("흰 부분이 줄어들기 시작하기까지(초)")]
    [SerializeField] private float delayTime = 0.3f;
    [Tooltip("흰 부분 줄어드는 속도 (초당 비율)")]
    [SerializeField] private float delaySpeed = 1.5f;

    private Transform _target;
    private Transform _camera;
    private float _ratio = 1f, _delayRatio = 1f;
    private float _delayStartTime, _hideTime;

    private void Awake()
    {
        _target = health.transform;
        if (Camera.main != null) _camera = Camera.main.transform;
        health.OnHealthChanged += HandleHealthChanged;
    }

    private void OnDestroy() => health.OnHealthChanged -= HandleHealthChanged;

    private void HandleHealthChanged(int current, int max)
    {
        float ratio = max > 0 ? (float)current / max : 0f;
        bool isReset = ratio >= _ratio; // 스폰·회복
        _ratio = ratio;

        if (isReset)
        {
            _delayRatio = ratio;
            visual.SetActive(hideDelay <= 0f);
        }
        else
        {
            _delayStartTime = Time.time + delayTime;
            _hideTime = Time.time + hideDelay;
            visual.SetActive(true);
        }

        if (current <= 0) visual.SetActive(false); // 사망 모션 중엔 숨김

        ApplyBar(fill, _ratio);
        ApplyBar(delayFill, _delayRatio);
        enabled = visual.activeSelf;
    }

    private void LateUpdate()
    {
        // 위치·방향 (카메라를 향함)
        Vector3 toCam = Vector3.zero;
        if (_camera != null)
        {
            transform.rotation = _camera.rotation;
            toCam = -_camera.forward;
            toCam.y = 0f;
            toCam.Normalize();
        }
        transform.position = _target.position + worldOffset + toCam * towardCamera;

        // 흰 부분 줄이기
        if (_delayRatio > _ratio && Time.time >= _delayStartTime)
        {
            _delayRatio = Mathf.MoveTowards(_delayRatio, _ratio, delaySpeed * Time.deltaTime);
            ApplyBar(delayFill, _delayRatio);
        }

        // 일정 시간 뒤 숨김
        if (hideDelay > 0f && Time.time >= _hideTime && _delayRatio <= _ratio)
        {
            visual.SetActive(false);
            enabled = false;
        }
    }

    // 왼쪽 기준으로 가로 비율 적용 (막대 폭 1 기준)
    private static void ApplyBar(Transform bar, float ratio)
    {
        Vector3 scale = bar.localScale;
        scale.x = ratio;
        bar.localScale = scale;
        Vector3 pos = bar.localPosition;
        pos.x = (ratio - 1f) * 0.5f;
        bar.localPosition = pos;
    }
}
