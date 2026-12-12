using UnityEngine;

/// <summary>
/// 회피 연출: 대시 = 잔상 트레일, 구르기 = 몸체 한 바퀴 회전 + 찌그러짐
/// 몸체(body)는 콜라이더와 분리된 자식 메시
/// </summary>
[RequireComponent(typeof(PlayerDodge))]
public class PlayerDodgeVisual : MonoBehaviour
{
    [SerializeField] private Transform body;
    [SerializeField] private TrailRenderer dashTrail;
    [SerializeField] private float rollSquash = 0.75f; // 구르는 동안 세로 비율

    private PlayerDodge _dodge;
    private Vector3 _bodyScale;
    private Quaternion _bodyRotation;
    private DodgeType _type;
    private float _startTime, _duration;

    private void Awake()
    {
        _dodge = GetComponent<PlayerDodge>();
        _bodyScale = body.localScale;
        _bodyRotation = body.localRotation;
        _dodge.OnDodgeStarted += HandleStarted;
        _dodge.OnDodgeEnded += HandleEnded;
        if (dashTrail != null) dashTrail.emitting = false;
        enabled = false; // 구르는 동안만 Update
    }

    private void OnDestroy()
    {
        _dodge.OnDodgeStarted -= HandleStarted;
        _dodge.OnDodgeEnded -= HandleEnded;
    }

    private void HandleStarted(DodgeData data)
    {
        _type = data.dodgeType;
        _startTime = Time.time;
        _duration = Mathf.Max(0.01f, data.duration);

        if (_type == DodgeType.Dash)
        {
            if (dashTrail != null) { dashTrail.Clear(); dashTrail.emitting = true; }
        }
        else enabled = true;
    }

    private void HandleEnded()
    {
        if (dashTrail != null) dashTrail.emitting = false;
        enabled = false;
        body.localScale = _bodyScale;
        body.localRotation = _bodyRotation;
    }

    private void Update()
    {
        float t = Mathf.Clamp01((Time.time - _startTime) / _duration);
        body.localRotation = _bodyRotation * Quaternion.Euler(360f * t, 0f, 0f); // 앞으로 한 바퀴
        float squash = Mathf.Lerp(1f, rollSquash, Mathf.Sin(t * Mathf.PI));
        body.localScale = new Vector3(_bodyScale.x, _bodyScale.y * squash, _bodyScale.z);
    }
}
