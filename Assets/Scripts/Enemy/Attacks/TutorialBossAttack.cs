using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent), typeof(EnemyHealth))]
public class TutorialBossAttack : EnemyAttackBase
{
    private enum Pattern { Slam, Charge, Sweep, Leap }
    private enum Step { Warning, Moving, Impact, Stunned, Expanding }

    [SerializeField] private EnemyTelegraph circle;
    [SerializeField] private Transform body;
    [SerializeField, Range(0f, 1f)] private float phaseThreshold = 0.5f;
    [SerializeField, Min(0.1f)] private float comboWarning = 0.65f;
    [SerializeField, Min(0.05f)] private float impactTime = 0.22f;
    [Header("내려찍기")]
    [SerializeField] private float slamLength = 5f;
    [SerializeField] private float slamWidth = 3.5f;
    [SerializeField] private float heavyScale = 1.35f;
    [Header("돌진")]
    [SerializeField] private float chargeRange = 15f;
    [SerializeField] private float chargeWidth = 2.6f;
    [SerializeField, Min(1f)] private float chargeSpeed = 19f;
    [SerializeField] private float stunTime = 2f;
    [Header("휩쓸기와 도약")]
    [SerializeField] private float sweepRadius = 3.8f;
    [SerializeField, Min(0.1f)] private float leapTime = 0.6f;
    [SerializeField] private float leapHeight = 4f;
    [SerializeField] private float landingRadius = 3f;
    [Tooltip("2페이즈 착지 지점에서 충격파가 퍼지는 최대 거리(m)")]
    [SerializeField, Min(0.1f)] private float shockwaveRadius = 9f;
    [SerializeField] private ExpandingShockwave shockwave;
    [SerializeField] private float landingSearch = 2f;
    [Header("임시 모델 동작")]
    [SerializeField] private float slamAngle = 55f;
    [SerializeField] private float fallenAngle = 85f;

    private NavMeshAgent _agent;
    private EnemyHealth _health;
    private Transform _target;
    private Pattern _pattern;
    private Step _step;
    private bool _enhanced, _hit, _blocked, _nextSweep, _nextLeap;
    private int _strike;
    private float _timer, _distance, _travelled;
    private Vector3 _start, _landing, _marker;
    private readonly Collider[] _hits = new Collider[4];
    private readonly ObstacleHits _obstacles = new();

    private float SlamScale => _strike == 3 ? heavyScale : 1f;
    protected override float TelegraphLength => _pattern == Pattern.Charge ? _distance : slamLength * SlamScale;
    protected override float TelegraphWidth => _pattern == Pattern.Charge ? chargeWidth : slamWidth * SlamScale;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _health = GetComponent<EnemyHealth>();
    }

    // 가까우면 내려찍기와 휩쓸기, 멀면 돌진과 도약을 번갈아 쓴다.
    public override float Prepare(Transform target, float duration)
    {
        _target = target;
        _enhanced = _health.CurrentHealth <= _health.MaxHealth * phaseThreshold;
        _strike = 1;
        Vector3 delta = target.position - transform.position;
        delta.y = 0;
        if (delta.magnitude <= sweepRadius)
        {
            _pattern = _nextSweep ? Pattern.Sweep : Pattern.Slam;
            _nextSweep = !_nextSweep;
        }
        else
        {
            _pattern = _nextLeap ? Pattern.Leap : Pattern.Charge;
            _nextLeap = !_nextLeap;
        }
        return duration;
    }

    public override void BeginWindup(float duration)
    {
        _step = Step.Warning;
        _timer = duration;
        _start = transform.position;
        switch (_pattern)
        {
            case Pattern.Charge:
                _blocked = _agent.Raycast(_start + transform.forward * chargeRange, out NavMeshHit hit);
                _distance = _blocked ? Vector3.Dot(hit.position - _start, transform.forward) : chargeRange;
                _distance = Mathf.Clamp(_distance, 0f, chargeRange);
                base.BeginWindup(duration);
                break;
            case Pattern.Slam:
                body.localRotation = Quaternion.Euler(-slamAngle, 0, 0);
                base.BeginWindup(duration);
                break;
            case Pattern.Leap:
                _landing = NavMesh.SamplePosition(_target.position, out NavMeshHit floor, landingSearch, _agent.areaMask)
                    ? floor.position + Vector3.up * _agent.baseOffset : _start;
                circle.ShowCircle(_landing, landingRadius, duration + leapTime);
                _marker = circle.transform.position;
                break;
            case Pattern.Sweep:
                circle.ShowCircle(_start, sweepRadius, duration);
                break;
        }
    }

    public override void Execute(Transform target)
    {
        base.Execute(target);
        _obstacles.Begin();
        _hit = false;
        _travelled = 0;
        _timer = 0;
        if (_pattern == Pattern.Charge || _pattern == Pattern.Leap)
        {
            if (_pattern == Pattern.Leap) _agent.updatePosition = false;
            _step = Step.Moving;
            return;
        }
        circle.Hide();
        if (_pattern == Pattern.Slam)
        {
            body.localRotation = Quaternion.Euler(slamAngle, 0, 0);
            StrikeBox(_start, TelegraphLength, TelegraphWidth);
        }
        else StrikeCircle(sweepRadius);
        _step = Step.Impact;
    }

    public override bool Tick(float deltaTime)
    {
        if (_step == Step.Expanding) return shockwave.Tick(deltaTime, Damage);
        if (_step == Step.Warning)
        {
            _timer -= deltaTime;
            if (_timer <= 0f) Execute(_target);
            return false;
        }
        _timer += deltaTime;
        if (_step == Step.Moving)
        {
            if (_pattern == Pattern.Charge) MoveCharge(deltaTime);
            else MoveLeap();
            return false;
        }
        if (_step == Step.Stunned)
        {
            if (_timer < stunTime) return false;
            body.localRotation = Quaternion.identity;
            return true;
        }
        if (_pattern == Pattern.Sweep)
        {
            float turn = Mathf.Clamp01(_timer / impactTime) * 360f;
            body.localRotation = Quaternion.Euler(0, _strike == 1 ? turn : -turn, 0);
        }
        if (_timer < impactTime) return false;
        body.localRotation = Quaternion.identity;
        return !ContinueCombo();
    }

    private bool ContinueCombo()
    {
        if (_pattern == Pattern.Slam)
        {
            if (_strike >= (_enhanced ? 3 : 2)) return false;
        }
        else
        {
            if (!_enhanced || _strike > 1) return false;
        }
        _strike++;
        Vector3 dir = _target.position - transform.position;
        dir.y = 0;
        if (dir.sqrMagnitude > Mathf.Epsilon) transform.rotation = Quaternion.LookRotation(dir);
        BeginWindup(comboWarning);
        return true;
    }

    private void MoveCharge(float dt)
    {
        float step = Mathf.Min(chargeSpeed * dt, _distance - _travelled);
        // 길이 막혀도 보스 몸 앞쪽에 닿은 상자는 부순다.
        _obstacles.Box(_start + transform.forward * (_travelled + step * 0.5f),
            new Vector3(chargeWidth * 0.5f, _agent.height * 0.5f, _agent.radius + step * 0.5f),
            transform.rotation, Damage);
        if (!_hit && step > 0f) StrikeBox(_start + transform.forward * _travelled, step, chargeWidth);
        _travelled += step;
        _agent.Move(transform.forward * step);
        if (_travelled < _distance) return;

        _timer = 0;
        _step = _blocked ? Step.Stunned : Step.Impact;
        if (_blocked) body.localRotation = Quaternion.Euler(fallenAngle, 0, 0);
    }

    private void MoveLeap()
    {
        float t = Mathf.Clamp01(_timer / leapTime);
        // 착지 예고는 고정하고 피격 판정은 몸과 함께 이동한다.
        transform.position = Vector3.Lerp(_start, _landing, t) + Vector3.up * (4f * leapHeight * t * (1f - t));
        circle.transform.position = _marker;
        if (t < 1f) return;

        _agent.Warp(_landing);
        _agent.updatePosition = true;
        circle.Hide();
        StrikeCircle(landingRadius);
        _timer = 0;
        if (_enhanced)
        {
            shockwave.Launch(_target, shockwaveRadius, _agent.radius, Damage);
            _step = Step.Expanding;
            return;
        }
        _step = Step.Impact;
    }

    private void StrikeBox(Vector3 origin, float length, float width)
    {
        Vector3 center = origin + transform.forward * (length * 0.5f);
        Vector3 size = new Vector3(width, _agent.height, length);
        if (_pattern == Pattern.Slam) _obstacles.Box(center, size * 0.5f, transform.rotation, Damage);
        DealDamage(Physics.OverlapBoxNonAlloc(center, size * 0.5f, _hits, transform.rotation,
            targetMask, QueryTriggerInteraction.Ignore));
    }

    private void StrikeCircle(float radius)
    {
        _obstacles.Circle(transform.position, radius, Damage);
        DealDamage(Physics.OverlapSphereNonAlloc(transform.position, radius, _hits,
            targetMask, QueryTriggerInteraction.Ignore));
    }

    private void DealDamage(int count)
    {
        for (int i = 0; i < count; i++)
        {
            var player = _hits[i].GetComponentInParent<IDamageable>();
            if (player == null) continue;
            _hit = true;
            player.TakeDamage(Damage);
            return;
        }
    }

    public override void Cancel()
    {
        base.Cancel();
        shockwave.Hide();
        _agent.updatePosition = true;
        circle.Hide();
        body.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        _nextSweep = _nextLeap = false;
    }
}
