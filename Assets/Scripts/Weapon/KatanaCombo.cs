using UnityEngine;

// 애니메이션, 궤적, 피해가 같은 재생 시간을 사용한다.
[DefaultExecutionOrder(80)]
public sealed class KatanaCombo : MonoBehaviour, IMeleeSequence
{
    [System.Serializable]
    private struct Cut
    {
        public AnimationClip clip;
        [Tooltip("클립 안에서 잔상 시작, 접촉, 잔상 종료 프레임")]
        public Vector3 frames;
        public Color tint;
        [Min(0f)] public float damage;
        [Min(0.01f)] public float trailSeconds;
        [Min(0f)] public float edgeWidth, impactScale;
        public int State => Animator.StringToHash(clip.name);
    }

    [SerializeField] private Cut[] cuts;
    [SerializeField] private Cut draw;
    [SerializeField, Tooltip("검이 통과할 수 없는 벽과 기둥")] private LayerMask blockers;
    [SerializeField] private AnimationClip jogStart, runStart, sheathe, drawSheathe;
    [SerializeField, Min(0f)] private float blendSeconds = 0.065f;
    [SerializeField, Min(0f)] private float brakeSeconds = 0.14f;
    [SerializeField, Range(0, 1)] private float moveRatio = 0.16f;
    [SerializeField, Range(0, 1)] private float resumeAt = 0.8f;
    [SerializeField, Min(0f)] private float sheathedFrame = 31f, swapSheathedFrame = 40f;
    [SerializeField, Min(0f)] private float forwardThreshold = 0.65f;
    [SerializeField, Min(0f)] private float movingThreshold = 0.1f;

    private MeleeWeapon _weapon;
    private PlayerMover _mover;
    private PlayerRotator _aim;
    private PlayerSprint _sprint;
    private PlayerHealth _health;
    private Rigidbody _body;
    private Animator _animator;
    private BladeTrail _trail;
    private int _layer, _jog, _run, _sheathe, _draw, _drawSheathe;
    private int[] _states;
    private KatanaSwapMotion _swap;
    private float _start, _rate, _comboSeconds, _lead, _distance, _advanced;
    private int _entry, _nextHit;
    private float _recovery, _entrySpeed;
    private Vector3 _direction;
    private Cut _contact;

    public bool IsActive { get; private set; }
    public bool CanSheatheDash
    {
        get
        {
            if (!IsActive) return false;
            Cut first = _swap ? draw : cuts[0];
            float frame = ((Time.time - _start) * _rate - _lead) * first.clip.frameRate;
            return frame >= first.frames.x && _recovery * sheathe.frameRate < (_swap ? swapSheathedFrame : sheathedFrame);
        }
    }

    public void Bind(WeaponSystem weapons, Animator animator, BladeTrail trail)
    {
        _weapon = weapons.Melee;
        _mover = weapons.GetComponent<PlayerMover>();
        _aim = weapons.GetComponent<PlayerRotator>();
        _sprint = weapons.GetComponent<PlayerSprint>();
        _health = weapons.GetComponent<PlayerHealth>();
        _body = weapons.GetComponent<Rigidbody>();
        _animator = animator;
        _trail = trail;
        _layer = animator.GetLayerIndex("Slash");
        _jog = Animator.StringToHash(jogStart.name);
        _run = Animator.StringToHash(runStart.name);
        _sheathe = Animator.StringToHash(sheathe.name);
        _drawSheathe = Animator.StringToHash(drawSheathe.name);
        _draw = draw.State;
        _states = new int[cuts.Length];
        _comboSeconds = sheathe.length;
        for (int i = 0; i < cuts.Length; i++)
        {
            _states[i] = cuts[i].State;
            _comboSeconds += cuts[i].clip.length;
        }
        _health.OnDeath += Cancel;
        _weapon.OnContact += Hit;
    }

    private void OnDestroy()
    {
        if (_health) _health.OnDeath -= Cancel;
        if (_weapon) _weapon.OnContact -= Hit;
    }

    public void BeginAttack()
    {
        StartAction(null);
        _entrySpeed = _sprint.CurrentMultiplier;
        // 전진 연결 클립에는 준비와 첫 베기가 함께 들어 있다.
        Vector3 planar = Vector3.ProjectOnPlane(_body.linearVelocity, Vector3.up);
        if (planar.magnitude > movingThreshold && Vector3.Dot(planar.normalized, _direction) >= forwardThreshold)
        {
            bool running = _sprint.IsSprinting;
            _lead = (running ? runStart : jogStart).length - cuts[0].clip.length;
            _entry = running ? _run : _jog;
        }
        _rate = _comboSeconds / Mathf.Max(Mathf.Epsilon, _weapon.AttackInterval);
    }

    public void BeginDraw(KatanaSwapMotion motion, float distance)
    {
        StartAction(motion);
        _distance = distance;
        _advanced = 0f;
    }

    private void StartAction(KatanaSwapMotion motion)
    {
        _aim.FaceCursor();
        _direction = _body.transform.forward;
        _swap = motion;
        _start = Time.time;
        _lead = 0f;
        _entry = _states[0];
        _rate = 1f;
        _nextHit = 0;
        _recovery = -1f;
        IsActive = true;
    }

    public void Move(Vector3 direction)
    {
        float elapsed = Mathf.Max(0f, Time.fixedTime - _start) * _rate;
        if (_swap)
        {
            // 차이만 속도로 전달해 벽에서 막힌 거리를 다시 더하지 않는다.
            float travel = _distance * _swap.TravelProgress(elapsed + Time.fixedDeltaTime * 0.5f);
            _mover.SetPlanarVelocity(_direction * ((travel - _advanced) / Time.fixedDeltaTime));
            _advanced = travel;
            return;
        }
        float brake = brakeSeconds > 0f ? elapsed / brakeSeconds : 1f;
        float speed = Mathf.SmoothStep(_entrySpeed, moveRatio, brake);
        float recovery = (elapsed - _lead - _comboSeconds + sheathe.length) / sheathe.length;
        float resume = Mathf.InverseLerp(resumeAt, 1f, recovery);
        _mover.Move(direction, Mathf.Lerp(speed, 1f, resume));
    }

    private void Update()
    {
        if (!IsActive || Time.deltaTime <= 0f) return;
        float time = (Time.time - _start) * _rate;
        float length = _swap ? _swap.Duration : _comboSeconds + _lead;
        float weight = blendSeconds > 0f ? Mathf.Clamp01(Mathf.Min(time, length - time) / blendSeconds) : 1f;
        _animator.SetLayerWeight(_layer, weight);
        if (_swap)
        {
            _recovery = time - _swap.SheatheStart;
            if (_recovery < 0f) Pose(_draw, time, draw.clip.length);
            else Pose(_drawSheathe, _recovery, drawSheathe.length);
            return;
        }

        float local = time - _lead;
        for (int i = 0; i < cuts.Length; i++)
        {
            float seconds = cuts[i].clip.length;
            if (local < seconds)
            {
                if (i == 0) Pose(_entry, time, seconds + _lead);
                else Pose(_states[i], local, seconds);
                return;
            }
            local -= seconds;
        }
        _recovery = local;
        Pose(_sheathe, local, sheathe.length);
    }

    private void Pose(int state, float seconds, float length)
    {
        // Slash 층은 속도 0으로 두고 현재 시각을 직접 지정한다.
        _animator.Play(state, _layer, Mathf.Clamp01(seconds / length));
    }

    private void LateUpdate()
    {
        if (!IsActive || Time.deltaTime <= 0f) return;
        float time = (Time.time - _start) * _rate;
        float local = time - _lead;
        int count = _swap ? 1 : cuts.Length;
        for (int i = 0; i < count; i++)
        {
            Cut cut = _swap ? draw : cuts[i];
            float frame = local * cut.clip.frameRate;
            if (frame >= cut.frames.x && frame <= cut.frames.z)
                _trail.Sample(i, cut.tint, cut.trailSeconds / _rate, cut.edgeWidth);
            // 프레임을 건너뛰어도 같은 베기가 두 번 맞지 않는다.
            if (_nextHit == i && frame >= cut.frames.y - 0.5f)
            {
                _nextHit++;
                _contact = cut;
                _weapon.StrikeFree(cut.damage, blockers);
            }
            local -= cut.clip.length;
        }
        if (time >= (_swap ? _swap.Duration : _comboSeconds + _lead))
        {
            IsActive = false;
            _animator.SetLayerWeight(_layer, 0f);
        }
    }

    private void Hit(Vector3 point)
    {
        if (IsActive) _trail.Impact(point, _contact.tint, _contact.impactScale);
    }

    public void Cancel()
    {
        IsActive = false;
        _animator.SetLayerWeight(_layer, 0f);
        _trail.Clear();
    }
}
