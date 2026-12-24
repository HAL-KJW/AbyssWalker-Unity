using UnityEngine;

// 교체 발도 중 플레이어 캡슐만 적과 파괴물의 몸 충돌을 건너뛴다.
internal sealed class KatanaStep
{
    private readonly Rigidbody _body;
    private readonly CapsuleCollider _capsule;
    private readonly MeleeWeapon _weapon;
    private readonly int _walls;
    private Collider[] _targets = new Collider[16];
    private KatanaDrawSkill _skill;
    private Vector3 _origin, _direction, _half;
    private float _travelled, _radius, _height, _damage;
    private LayerMask _savedLayers;

    public KatanaStep(Rigidbody body, MeleeWeapon weapon, int walls)
    {
        _body = body;
        _capsule = body.GetComponent<CapsuleCollider>();
        _weapon = weapon;
        _walls = walls;
    }

    public void Begin(KatanaDrawSkill skill, Vector3 direction, float damage)
    {
        _skill = skill;
        _origin = _body.position;
        _direction = direction;
        _damage = damage;
        _travelled = 0f;
        _height = _capsule.height * 0.5f;
        _radius = _capsule.radius;
        _half = Vector3.up * (_height - _radius);
        _weapon.BeginSweep();
        _savedLayers = _capsule.excludeLayers;
        _capsule.excludeLayers = _savedLayers.value | _weapon.HitMask;
    }

    public void Advance(float elapsed)
    {
        if (!_skill) return;
        float next = _skill.Distance * _skill.Motion.TravelProgress(_skill.ClipTime(elapsed));
        float delta = Mathf.Max(0f, next - _travelled);
        Vector3 from = _body.position;
        float allowed = delta;
        if (Physics.CapsuleCast(from - _half, from + _half, _radius, _direction, out var hit,
                delta + _skill.Clearance, _walls, QueryTriggerInteraction.Ignore))
            allowed = Mathf.Clamp(hit.distance - _skill.Clearance, 0f, delta);

        // 짧게 나눠 검사해 빠른 이동도 바닥이 끊기면 멈춘다.
        float covered = 0f;
        while (covered < allowed)
        {
            float d = Mathf.Min(covered + _skill.ProbeSpacing, allowed);
            if (d <= covered || !HasFloor(from + _direction * d)) break;
            covered = d;
        }

        if (covered > 0f)
        {
            Vector3 to = from + _direction * covered;
            _body.position = to;
            _travelled += covered;
            Strike(from, to);
        }
        if (covered < delta || elapsed >= _skill.Duration) End();
    }

    private bool HasFloor(Vector3 point)
    {
        return Physics.Raycast(point, Vector3.down, out var floor, _height + _skill.GroundTolerance,
                   _skill.Ground, QueryTriggerInteraction.Ignore)
               && floor.distance >= _height - _skill.GroundTolerance;
    }

    private void Strike(Vector3 from, Vector3 to)
    {
        Vector3 center = (from + to) * 0.5f;
        Vector3 extents = new(_skill.HitRadius, _height - _skill.Clearance, Vector3.Distance(from, to) * 0.5f);
        Quaternion facing = Quaternion.LookRotation(_direction);
        int count;
        while (true)
        {
            count = Physics.OverlapBoxNonAlloc(center, extents, _targets, facing, _weapon.HitMask,
                QueryTriggerInteraction.Ignore);
            if (count < _targets.Length) break;
            System.Array.Resize(ref _targets, _targets.Length * 2);
        }
        for (int i = 0; i < count; i++)
        {
            Collider target = _targets[i];
            if (!target || !target.enabled || !target.gameObject.activeInHierarchy) continue;
            var damageable = target.GetComponentInParent<IDamageable>();
            if (damageable == null) continue;
            Vector3 point = target.ClosestPoint(center);
            if (Physics.Linecast(center, point, _walls, QueryTriggerInteraction.Ignore)) continue;
            _weapon.ApplyHit(damageable, point, _damage);
        }
    }

    public void End()
    {
        if (!_skill || !_capsule) return;
        // 생존한 적이나 상자 안에서 끝나면 지나온 쪽의 빈 자리로 물러난다.
        Vector3 pos = _body.position;
        for (float back = 0f; ; back += _skill.ProbeSpacing)
        {
            Vector3 p = back >= _travelled ? _origin : pos - _direction * back;
            if (HasFloor(p) && !Physics.CheckCapsule(p - _half, p + _half, _radius,
                    _walls | _weapon.HitMask, QueryTriggerInteraction.Ignore))
            {
                _body.position = p;
                break;
            }
            if (back >= _travelled) break;
        }
        _capsule.excludeLayers = _savedLayers;
        _skill = null;
    }
}
