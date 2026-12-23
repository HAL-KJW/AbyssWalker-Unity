using System;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent), typeof(EnemyHealth))]
public class TutorialBossAttack : EnemyAttackBase
{
    // 모델 모션 연동용 단계 (TutorialBossAnimator가 받아 클립으로 바꾼다)
    public enum Motion
    {
        SlamWindup, SlamReWindup, SlamHeavyWindup, SlamStrike, SlamHeavyStrike,
        SweepWindup, SweepReverseWindup, SweepSpin, SweepReverseSpin,
        ChargeWindup, ChargeReWindup, ChargeRun, ChargeStop, ChargeCrash,
        LeapWindup, LeapAir, LeapLand, LeapLandShock, Enrage
    }

    private enum Pattern { Slam, Charge, Sweep, Leap, Enrage }
    private enum Step { Warning, Moving, Impact, Stunned, Expanding }

    [SerializeField] private EnemyTelegraph circle;
    [SerializeField, Range(0f, 1f)] private float phaseThreshold = 0.5f;
    [Tooltip("2페이즈 진입 포효 시간(초). 뒤이은 회복 시간까지 포효 모션이 이어진다")]
    [SerializeField, Min(0f)] private float enrageTime = 1.4f;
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
    [Header("피격 강도 (충격파는 ExpandingShockwave에서 설정)")]
    [SerializeField] private HitStrength slamHit = HitStrength.Light;
    [SerializeField] private HitStrength sweepHit = HitStrength.Light;
    [SerializeField] private HitStrength chargeHit = HitStrength.Heavy;
    [SerializeField] private HitStrength landingHit = HitStrength.Heavy;

    private NavMeshAgent _agent;
    private Collider _body;
    private LayerMask? _groundExclusions;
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

    public bool Enhanced => _enhanced;
    /// <summary>모션 단계 시작 (단계, 맞춰야 할 시간. 0이면 원래 속도)</summary>
    public event Action<Motion, float> OnMotion;

    private float SlamScale => _strike == 3 ? heavyScale : 1f;
    protected override float TelegraphLength => _pattern == Pattern.Charge ? _distance : slamLength * SlamScale;
    protected override float TelegraphWidth => _pattern == Pattern.Charge ? chargeWidth : slamWidth * SlamScale;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _body = GetComponent<Collider>();
        _health = GetComponent<EnemyHealth>();
    }

    // 가까우면 내려찍기와 휩쓸기, 멀면 돌진과 도약을 번갈아 쓴다.
    public override float Prepare(Transform target, float duration)
    {
        _target = target;
        _strike = 1;
        // 체력이 기준 아래로 처음 내려가면 공격 대신 포효하며 2페이즈 진입
        if (!_enhanced && _health.CurrentHealth <= _health.MaxHealth * phaseThreshold)
        {
            _enhanced = true;
            _pattern = Pattern.Enrage;
            return enrageTime;
        }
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
                Raise(_strike == 1 ? Motion.ChargeWindup : Motion.ChargeReWindup, duration);
                _blocked = _agent.Raycast(_start + transform.forward * chargeRange, out NavMeshHit hit);
                _distance = _blocked ? Vector3.Dot(hit.position - _start, transform.forward) : chargeRange;
                _distance = Mathf.Clamp(_distance, 0f, chargeRange);
                base.BeginWindup(duration);
                break;
            case Pattern.Slam:
                Raise(_strike == 1 ? Motion.SlamWindup : _strike == 2 ? Motion.SlamReWindup : Motion.SlamHeavyWindup, duration);
                base.BeginWindup(duration);
                break;
            case Pattern.Leap:
                Raise(Motion.LeapWindup, duration);
                _landing = NavMesh.SamplePosition(_target.position, out NavMeshHit floor, landingSearch, _agent.areaMask)
                    ? floor.position + Vector3.up * _agent.baseOffset : _start;
                circle.ShowCircle(_landing, landingRadius, duration + leapTime);
                _marker = circle.transform.position;
                break;
            case Pattern.Sweep:
                Raise(_strike == 1 ? Motion.SweepWindup : Motion.SweepReverseWindup, duration);
                circle.ShowCircle(_start, sweepRadius, duration);
                break;
            case Pattern.Enrage:
                Raise(Motion.Enrage, 0f);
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
        if (_pattern == Pattern.Enrage) return;
        if (_pattern == Pattern.Charge || _pattern == Pattern.Leap)
        {
            if (_pattern == Pattern.Leap)
            {
                _agent.updatePosition = false;
                // 하강 중 플레이어와 손에 든 무기를 함께 누르지 않게 한다.
                _groundExclusions = _body.excludeLayers;
                _body.excludeLayers |= targetMask;
            }
            Raise(_pattern == Pattern.Charge ? Motion.ChargeRun : Motion.LeapAir,
                _pattern == Pattern.Charge ? 0f : leapTime);
            _step = Step.Moving;
            return;
        }
        circle.Hide();
        if (_pattern == Pattern.Slam)
        {
            Raise(_strike == 3 ? Motion.SlamHeavyStrike : Motion.SlamStrike, impactTime);
            StrikeBox(_start, TelegraphLength, TelegraphWidth, slamHit);
        }
        else
        {
            Raise(_strike == 1 ? Motion.SweepSpin : Motion.SweepReverseSpin, impactTime);
            StrikeCircle(sweepRadius, sweepHit);
        }
        _step = Step.Impact;
    }

    public override bool Tick(float deltaTime)
    {
        if (_pattern == Pattern.Enrage) return true;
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
            return _timer >= stunTime;
        }
        if (_timer < impactTime) return false;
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
        if (!_hit && step > 0f) StrikeBox(_start + transform.forward * _travelled, step, chargeWidth, chargeHit);
        _travelled += step;
        _agent.Move(transform.forward * step);
        if (_travelled < _distance) return;

        _timer = 0;
        _step = _blocked ? Step.Stunned : Step.Impact;
        if (_blocked) Raise(Motion.ChargeCrash, stunTime);
        else Raise(Motion.ChargeStop, impactTime);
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
        StrikeCircle(landingRadius, landingHit);
        _timer = 0;
        if (_enhanced)
        {
            Raise(Motion.LeapLandShock, 0f);
            shockwave.Launch(_target, shockwaveRadius, _agent.radius, Damage);
            _step = Step.Expanding;
        }
        else
        {
            Raise(Motion.LeapLand, impactTime);
            _step = Step.Impact;
        }
        ResolveLandingContact();
    }

    private void ResolveLandingContact()
    {
        // 두 캡슐의 축이 일치하면 위로 튈 수 있어 수평 분리 방향만 잡아 준다.
        if (_target.TryGetComponent(out Rigidbody player))
        {
            float offset = _body.contactOffset;
            Vector3 delta = player.position - transform.position;
            delta.y = 0f;
            if (delta.sqrMagnitude < offset * offset)
                player.position += Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized * offset - delta;
        }

        RestoreBodyCollision();
    }

    private void RestoreBodyCollision()
    {
        if (!_groundExclusions.HasValue) return;
        _body.excludeLayers = _groundExclusions.Value;
        _groundExclusions = null;
    }

    private void StrikeBox(Vector3 origin, float length, float width, HitStrength strength)
    {
        Vector3 center = origin + transform.forward * (length * 0.5f);
        Vector3 size = new Vector3(width, _agent.height, length);
        if (_pattern == Pattern.Slam) _obstacles.Box(center, size * 0.5f, transform.rotation, Damage);
        DealDamage(Physics.OverlapBoxNonAlloc(center, size * 0.5f, _hits, transform.rotation,
            targetMask, QueryTriggerInteraction.Ignore), strength);
    }

    private void StrikeCircle(float radius, HitStrength strength)
    {
        _obstacles.Circle(transform.position, radius, Damage);
        DealDamage(Physics.OverlapSphereNonAlloc(transform.position, radius, _hits,
            targetMask, QueryTriggerInteraction.Ignore), strength);
    }

    private void DealDamage(int count, HitStrength strength)
    {
        for (int i = 0; i < count; i++)
        {
            var player = _hits[i].GetComponentInParent<IDamageable>();
            if (player == null) continue;
            _hit = true;
            player.TakeDamage(Damage, strength: strength);
            return;
        }
    }

    private void Raise(Motion motion, float duration) => OnMotion?.Invoke(motion, duration);

    // 풀에서 다시 꺼내면 1페이즈부터
    private void OnEnable() => _enhanced = false;

    private void OnDisable() => RestoreBodyCollision();

    public override void Cancel()
    {
        RestoreBodyCollision();
        base.Cancel();
        shockwave.Hide();
        _agent.updatePosition = true;
        circle.Hide();
        _nextSweep = _nextLeap = false;
    }
}
