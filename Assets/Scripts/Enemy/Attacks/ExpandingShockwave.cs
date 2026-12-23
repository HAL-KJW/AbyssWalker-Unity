using UnityEngine;

/// <summary>보스 착지 지점에서 퍼지는 고리. 한 번 닿으면 무적이어도 판정 종료.</summary>
[RequireComponent(typeof(MeshRenderer))]
public class ExpandingShockwave : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float speed = 8f;
    [SerializeField, Min(0.01f)] private float width = 0.32f;
    [SerializeField] private HitStrength hitStrength = HitStrength.Light;

    private static readonly int RadiusId = Shader.PropertyToID("_Radius");
    private static readonly int WidthId = Shader.PropertyToID("_Width");
    private MeshRenderer _ring;
    private MaterialPropertyBlock _properties;
    private Collider _target;
    private IDamageable _receiver;
    private float _radius, _limit, _previousGap;
    private bool _resolved;
    private readonly ObstacleHits _obstacles = new();

    private void Awake()
    {
        _ring = GetComponent<MeshRenderer>();
        _properties = new MaterialPropertyBlock();
        _ring.enabled = false;
    }

    public void Launch(Transform target, float limit, float bodyRadius, int damage)
    {
        if (_target == null || _target.transform != target)
        {
            _target = target.GetComponent<Collider>();
            _receiver = target.GetComponent<IDamageable>();
        }
        _limit = limit;
        _radius = Mathf.Min(limit, bodyRadius + width);
        _obstacles.Begin();
        _resolved = _target == null || _receiver == null;
        if (!_resolved) _previousGap = DistanceToTarget();
        transform.localScale = Vector3.one * (2f * (limit + width));
        _properties.SetFloat(WidthId, width);
        Advance(damage);
    }

    public bool Tick(float dt, int damage)
    {
        if (_radius >= _limit)
        {
            Hide();
            return true;
        }
        _radius = Mathf.Min(_limit, _radius + speed * dt);
        Advance(damage);
        return false;
    }

    private void Advance(int damage)
    {
        Draw();
        _obstacles.Circle(transform.position, _radius, damage);
        if (!_resolved && _target != null)
        {
            // 이전 프레임과 현재 프레임 사이에 고리를 지나친 경우도 포함한다.
            float gap = DistanceToTarget() - _radius;
            float reach = _target.bounds.extents.x;
            if (Mathf.Min(gap, _previousGap) <= reach && Mathf.Max(gap, _previousGap) >= -width - reach)
            {
                _resolved = true;
                _receiver.TakeDamage(damage, strength: hitStrength);
            }
            _previousGap = gap;
        }
    }

    private float DistanceToTarget()
    {
        Vector3 offset = _target.bounds.center - transform.position;
        offset.y = 0;
        return offset.magnitude;
    }

    private void Draw()
    {
        _properties.SetFloat(RadiusId, _radius);
        _ring.SetPropertyBlock(_properties);
        _ring.enabled = true;
    }

    public void Hide() => _ring.enabled = false;
}
