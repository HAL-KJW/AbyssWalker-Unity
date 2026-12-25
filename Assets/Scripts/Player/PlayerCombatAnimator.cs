using UnityEngine;

// 물리와 전투 결과를 시각 모델에만 전달한다.
[RequireComponent(typeof(WeaponSystem), typeof(PlayerDodge), typeof(PlayerSprint))]
[RequireComponent(typeof(PlayerHealth), typeof(PlayerMover))]
public sealed class PlayerCombatAnimator : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private GameObject rangedVisual;
    [SerializeField] private GameObject meleeVisual;
    [SerializeField, Min(0)] private float directionDamping = 0.06f;
    [SerializeField, Min(0)] private float movementThreshold = 0.1f;

    [Header("Claude 모션")]
    [SerializeField, Tooltip("권총·단검의 Codex/Claude 모션 선택")] private WeaponMotionSet motions;
    [SerializeField, Min(0), Tooltip("사격 뒤 조준 자세를 유지하는 시간")] private float aimHold = 0.45f;
    [SerializeField, Min(0.01f), Tooltip("상체 공격 자세로 들어가는 시간")] private float raiseTime = 0.03f;
    [SerializeField, Min(0.01f), Tooltip("상체 공격 자세를 푸는 시간")] private float lowerTime = 0.2f;
    [SerializeField, Min(0), Tooltip("이동과 베기 사이를 잇는 시간")] private float baseFade = 0.08f;
    [SerializeField, Range(95f, 130f), Tooltip("옆걸음에서 뒷걸음으로 바뀌는 각도")] private float backpedalAngle = 112.5f;
    [SerializeField, Range(0f, 15f), Tooltip("경계에서 걸음이 번갈아 바뀌지 않게 두는 여유 각도")] private float backpedalMargin = 6f;

    private static readonly int MoveX = Animator.StringToHash("MoveX");
    private static readonly int MoveZ = Animator.StringToHash("MoveZ");
    private static readonly int MoveRate = Animator.StringToHash("MoveRate");
    private static readonly int ActionRate = Animator.StringToHash("ActionRate");
    private static readonly int DodgeRate = Animator.StringToHash("DodgeRate");
    private static readonly int Aim = Animator.StringToHash("Upper.Pistol_Aim");
    private static readonly int Ready = Animator.StringToHash("Upper.Dagger_Idle");
    private static readonly int Fire = Animator.StringToHash("Upper.Pistol_Fire");
    private static readonly int Swing = Animator.StringToHash("Upper.Dagger_Attack");
    private static readonly int Reload = Animator.StringToHash("Upper.Pistol_Reload");
    private static readonly int LightHit = Animator.StringToHash("Hit.Hit_Light");
    private static readonly int HeavyHit = Animator.StringToHash("Hit.Hit_Heavy");
    private static readonly int NoHit = Animator.StringToHash("Hit.Empty");
    private static readonly int Roll = Animator.StringToHash("Dodge.Pistol_Roll");
    private static readonly int Dash = Animator.StringToHash("Dodge.Dagger_Dash");
    private static readonly int Move = Animator.StringToHash("Base Layer.Move");
    private static readonly int PistolMove = Animator.StringToHash("Base Layer.Claude_Pistol_Move");
    private static readonly int DaggerMove = Animator.StringToHash("Base Layer.Claude_Dagger_Move");
    private static readonly int DaggerSlash = Animator.StringToHash("Base Layer.Claude_Dagger_Slash");
    private static readonly int ClaudeAim = Animator.StringToHash("Upper.Claude_Pistol_Aim");
    private static readonly int ClaudeFire = Animator.StringToHash("Upper.Claude_Pistol_Fire");
    private static readonly int ClaudeReload = Animator.StringToHash("Upper.Claude_Pistol_Reload");
    private static readonly int ClaudeSwing = Animator.StringToHash("Upper.Claude_Dagger_Attack");
    private static readonly int ClaudeRoll = Animator.StringToHash("Dodge.Claude_Pistol_Roll");
    private static readonly int ClaudeDash = Animator.StringToHash("Dodge.Claude_Dagger_Dash");

    private WeaponSystem _weapons;
    private PlayerDodge _dodge;
    private PlayerSprint _sprint;
    private PlayerHealth _health;
    private PlayerMover _mover;
    private int _lastFireFrame = -1, _lastSwingFrame = -1;
    private Rigidbody _body;
    private int _upperLayer, _hitLayer, _dodgeLayer;
    private WeaponTrial _trial;
    private RuntimeAnimatorController _defaultController;
    private TorsoStabilizer _torso;
    private bool _claude, _moving, _slashing;
    private float _upperUntil, _legYaw;
    private bool _backpedal;

    private bool Ranged => _weapons.CurrentWeapon == _weapons.Ranged;
    private bool UseClaude => !_trial && motions
        && (Ranged ? motions.Pistol : motions.Dagger) == WeaponMotionSet.Version.Claude;

    private void Awake()
    {
        _weapons = GetComponent<WeaponSystem>();
        _dodge = GetComponent<PlayerDodge>();
        _sprint = GetComponent<PlayerSprint>();
        _health = GetComponent<PlayerHealth>();
        _mover = GetComponent<PlayerMover>();
        _body = GetComponent<Rigidbody>();
        _defaultController = animator.runtimeAnimatorController;
        CacheLayers();
        _torso = new TorsoStabilizer(animator);
    }

    public void Bind(WeaponTrial trial, RuntimeAnimatorController controller)
    {
        _trial = trial;
        rangedVisual.SetActive(false);
        meleeVisual.SetActive(false);
        animator.runtimeAnimatorController = controller;
        _claude = false;
        CacheLayers();
        _trial.Bind(animator, rangedVisual.transform.parent);
    }

    // 기본 권총·단검 모션으로 되돌린다. 소품 표시는 다음 무기 장착 때 맞춘다.
    public void Unbind()
    {
        _trial = null;
        animator.runtimeAnimatorController = _defaultController;
        _claude = _slashing = false;
        _upperUntil = 0f;
        CacheLayers();
    }

    private void CacheLayers()
    {
        _upperLayer = animator.GetLayerIndex("Upper");
        _hitLayer = animator.GetLayerIndex("Hit");
        _dodgeLayer = animator.GetLayerIndex("Dodge");
    }

    private void OnEnable()
    {
        _weapons.OnWeaponSwapped += Equip;
        _weapons.Ranged.OnFired += OnFire;
        _weapons.Ranged.OnReloadStateChanged += OnReload;
        _weapons.Melee.OnSwing += OnSwing;
        _health.OnSurvivedHit += OnHit;
        _health.OnDeath += ClearHit;
        _dodge.OnDodgeStarted += BeginDodge;
        _dodge.OnDodgeEnded += EndDodge;
        if (_weapons.CurrentWeapon != null) Equip(_weapons.CurrentWeapon);
    }

    private void OnDisable()
    {
        _weapons.OnWeaponSwapped -= Equip;
        _weapons.Ranged.OnFired -= OnFire;
        _weapons.Ranged.OnReloadStateChanged -= OnReload;
        _weapons.Melee.OnSwing -= OnSwing;
        _health.OnSurvivedHit -= OnHit;
        _health.OnDeath -= ClearHit;
        _dodge.OnDodgeStarted -= BeginDodge;
        _dodge.OnDodgeEnded -= EndDodge;
    }

    private void Update()
    {
        if (_dodge.IsDodging) return;
        Vector3 local = transform.InverseTransformDirection(_body.linearVelocity);
        local.y = 0;
        // 트리 반경 1은 걷기, 2는 달리기
        bool moving = _moving = local.sqrMagnitude > movementThreshold * movementThreshold;
        Vector3 input = moving
            ? local.normalized * (_sprint.IsSprinting ? 2f : 1f) : Vector3.zero;
        input = SplitLegYaw(input);
        float rate = moving ? _mover.HitSpeedMultiplier : 1f;
        if (_trial && moving) rate = _trial.MoveRate(local.magnitude, _sprint.IsSprinting);
        animator.SetFloat(MoveRate, rate);
        animator.SetFloat(MoveX, input.x, directionDamping, Time.deltaTime);
        animator.SetFloat(MoveZ, input.z, directionDamping, Time.deltaTime);
        if (_trial) return;
        if (UseClaude != _claude) Equip(_weapons.CurrentWeapon);
        if (_claude) UpdateClaude();
    }

    private void LateUpdate()
    {
        if (_dodge.IsDodging) return;
        if (_trial) _torso.Apply(_trial.TorsoWeight, _legYaw * _trial.LegWeight);
        else if (_claude) _torso.Apply(animator.GetLayerWeight(_upperLayer), _legYaw);
    }

    // 옆걸음(90도)과 뒷걸음(135도)은 골반 방향이 반대라 섞지 않는다.
    // 가까운 쪽 걸음만 쓰고, 남는 각도는 하체를 돌려 맞춘다.
    private Vector3 SplitLegYaw(Vector3 input)
    {
        float target = 0f;
        if (input != Vector3.zero && (_trial ? _trial.UsesClaude : _claude))
        {
            float angle = Vector3.SignedAngle(Vector3.forward, input, Vector3.up);
            float size = Mathf.Abs(angle);
            _backpedal = size > backpedalAngle + (_backpedal ? -backpedalMargin : backpedalMargin);
            float step = _backpedal ? Mathf.Max(size, 135f) : Mathf.Min(size, 90f);
            target = (size - step) * Mathf.Sign(angle);
            input = Quaternion.AngleAxis(-target, Vector3.up) * input;
        }
        _legYaw = Mathf.Lerp(_legYaw, target, 1f - Mathf.Exp(-Time.deltaTime / Mathf.Max(0.001f, directionDamping)));
        return input;
    }

    // 공격하는 동안만 상체 층을 켜고, 움직이면 베기 하체를 이동으로 넘긴다.
    private void UpdateClaude()
    {
        bool active = Time.time < _upperUntil || Ranged && _weapons.Ranged.IsReloading;
        float weight = Mathf.MoveTowards(animator.GetLayerWeight(_upperLayer), active ? 1f : 0f,
            Time.deltaTime / (active ? raiseTime : lowerTime));
        animator.SetLayerWeight(_upperLayer, weight);
        if (!_slashing) return;
        if (_moving) animator.CrossFadeInFixedTime(DaggerMove, baseFade, 0);
        if (_moving || !active) _slashing = false;
    }

    private void EquipClaude(bool ranged)
    {
        // 교체 스킬이 같은 프레임에 시작한 공격 모션은 지우지 않는다.
        bool acting = (ranged ? _lastFireFrame : _lastSwingFrame) == Time.frameCount;
        if (ranged || !acting) _slashing = false;
        if (!_slashing) animator.CrossFadeInFixedTime(ranged ? PistolMove : DaggerMove, baseFade, 0);
        if (acting) return;
        _upperUntil = 0f;
        animator.SetLayerWeight(_upperLayer, 0f);
        if (ranged) animator.Play(ClaudeAim, _upperLayer, 0f);
    }

    private void Equip(Weapon weapon)
    {
        bool ranged = weapon == _weapons.Ranged;
        if (_trial)
        {
            _trial.Show(ranged);
            return;
        }
        rangedVisual.SetActive(ranged);
        meleeVisual.SetActive(!ranged);
        bool wasClaude = _claude;
        _claude = UseClaude;
        if (_claude)
        {
            EquipClaude(ranged);
            return;
        }
        if (wasClaude)
        {
            _slashing = false;
            animator.SetLayerWeight(_upperLayer, 1f);
            animator.CrossFadeInFixedTime(Move, baseFade, 0);
        }
        // 교체 직전에 발사한 모션을 조준 자세로 덮지 않는다.
        if (ranged && _lastFireFrame == Time.frameCount) return;
        animator.Play(ranged ? Aim : Ready, _upperLayer, 0f);
    }

    private void OnFire()
    {
        if (_trial)
        {
            _trial.Fire();
            return;
        }
        _lastFireFrame = Time.frameCount;
        bool claude = UseClaude;
        Attack(claude ? ClaudeFire : Fire, _weapons.Ranged);
        if (!claude) return;
        _upperUntil = Time.time + aimHold;
    }

    private void OnSwing(float range, float angle)
    {
        if (_trial) return;
        _lastSwingFrame = Time.frameCount;
        bool claude = UseClaude;
        Attack(claude ? ClaudeSwing : Swing, _weapons.Melee);
        if (!claude) return;
        _upperUntil = Time.time + _weapons.Melee.AttackInterval;
        if (_moving) return;
        // 서서 벨 때는 발과 골반까지 함께 쓴다.
        _slashing = true;
        animator.CrossFadeInFixedTime(DaggerSlash, raiseTime, 0, 0f);
    }

    private void Attack(int state, Weapon weapon)
    {
        animator.SetFloat(ActionRate, 1f / Mathf.Max(Mathf.Epsilon, weapon.AttackInterval));
        animator.Play(state, _upperLayer, 0f);
    }

    private void OnReload(bool active)
    {
        if (_weapons.CurrentWeapon != _weapons.Ranged) return;
        if (active) animator.SetFloat(ActionRate, 1f / Mathf.Max(Mathf.Epsilon, _weapons.Ranged.RangedStats.ReloadTime));
        if (_trial)
        {
            _trial.Reload(active);
            return;
        }
        if (UseClaude)
        {
            animator.Play(active ? ClaudeReload : ClaudeAim, _upperLayer, 0f);
            if (!active) _upperUntil = Time.time + aimHold;
            return;
        }
        animator.Play(active ? Reload : Aim, _upperLayer, 0f);
    }

    private void OnHit(HitStrength strength)
    {
        animator.Play(strength == HitStrength.Heavy ? HeavyHit : LightHit, _hitLayer, 0f);
    }

    private void ClearHit() => animator.Play(NoHit, _hitLayer, 0f);

    private void BeginDodge(DodgeData data)
    {
        animator.SetLayerWeight(_dodgeLayer, 1f);
        animator.SetFloat(DodgeRate, 1f / Mathf.Max(Mathf.Epsilon, data.duration));
        if (_trial)
        {
            _trial.Dodge();
            return;
        }
        bool dash = data.dodgeType == DodgeType.Dash;
        if (UseClaude) animator.Play(dash ? ClaudeDash : ClaudeRoll, _dodgeLayer, 0f);
        else animator.Play(dash ? Dash : Roll, _dodgeLayer, 0f);
    }

    private void EndDodge() => animator.SetLayerWeight(_dodgeLayer, 0f);
}
