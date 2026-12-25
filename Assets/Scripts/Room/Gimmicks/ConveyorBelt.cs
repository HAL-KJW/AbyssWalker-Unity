using UnityEngine;

/// <summary>
/// 위에 있는 플레이어와 적을 실어 나르는 벨트. 파란 축(Z)이 앞쪽이고, 오브젝트를 돌리면 방향도 바뀐다.
/// 속도와 방향은 플레이 중에도 바꿀 수 있다. 실어 나르는 범위는 Box Collider로 정하고,
/// 다음 벨트와 겹친 곳에서는 두 힘이 더해져 모서리를 부드럽게 돈다.
/// </summary>
[DefaultExecutionOrder(50)] // 이동 입력 뒤, PlayerMover의 최종 적용 앞
[RequireComponent(typeof(BoxCollider))]
public sealed class ConveyorBelt : MonoBehaviour
{
    public enum Direction { Forward, Backward }

    [SerializeField] private Direction direction = Direction.Forward;
    [SerializeField, Min(0f), Tooltip("초당 이동 거리(m). 0이면 멈춘다.")] private float speed = 2f;
    [SerializeField, Tooltip("실어 나를 대상의 레이어")] private LayerMask targets;

    [Header("표시")]
    [SerializeField, Tooltip("벨트를 따라 흐르는 화살표. 같은 간격으로 순서대로 둔다.")] private Transform[] arrows;

    private static readonly Collider[] Hits = new Collider[32];

    private BoxCollider _area;
    private float[] _offsets;
    private float _loopStart, _loopLength, _scroll;

    private float SignedSpeed => direction == Direction.Forward ? speed : -speed;

    private void Awake()
    {
        _area = GetComponent<BoxCollider>();
        _offsets = new float[arrows.Length];
        for (int i = 0; i < arrows.Length; i++) _offsets[i] = arrows[i].localPosition.z;
        if (arrows.Length < 2) return;
        float spacing = _offsets[1] - _offsets[0];
        _loopStart = _offsets[0] - spacing * 0.5f;
        _loopLength = spacing * arrows.Length;
    }

    private void FixedUpdate()
    {
        if (speed <= 0f) return;
        Vector3 velocity = transform.forward * SignedSpeed;
        int count = Physics.OverlapBoxNonAlloc(transform.TransformPoint(_area.center), _area.size * 0.5f,
            Hits, transform.rotation, targets, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
            // 손에 든 소품은 빼고, 몸 중심이 벨트 위에 있을 때만 나른다.
            if (Hits[i].TryGetComponent(out IConveyable target) && Contains(Hits[i].transform.position))
                target.Carry(velocity);
    }

    private bool Contains(Vector3 point)
    {
        Vector3 local = transform.InverseTransformPoint(point) - _area.center;
        return Mathf.Abs(local.x) <= _area.size.x * 0.5f && Mathf.Abs(local.z) <= _area.size.z * 0.5f;
    }

    private void Update()
    {
        if (_loopLength <= 0f) return;
        _scroll = Mathf.Repeat(_scroll + SignedSpeed * Time.deltaTime, _loopLength);
        Quaternion facing = Quaternion.Euler(0f, direction == Direction.Forward ? 0f : 180f, 0f);
        for (int i = 0; i < arrows.Length; i++)
        {
            Vector3 position = arrows[i].localPosition;
            position.z = _loopStart + Mathf.Repeat(_offsets[i] - _loopStart + _scroll, _loopLength);
            arrows[i].localPosition = position;
            arrows[i].localRotation = facing;
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Vector3 flow = transform.forward * SignedSpeed;
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(transform.position + Vector3.up * 0.5f, flow);
        Gizmos.DrawSphere(transform.position + Vector3.up * 0.5f + flow, 0.2f);
    }
#endif
}
