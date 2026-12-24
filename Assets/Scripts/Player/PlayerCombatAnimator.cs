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

    private WeaponSystem _weapons;
    private PlayerDodge _dodge;
    private PlayerSprint _sprint;
    private PlayerHealth _health;
    private PlayerMover _mover;
    private int _lastFireFrame = -1;
    private Rigidbody _body;
    private int _upperLayer, _hitLayer, _dodgeLayer;
    private WeaponTrial _trial;

    private void Awake()
    {
        _weapons = GetComponent<WeaponSystem>();
        _dodge = GetComponent<PlayerDodge>();
        _sprint = GetComponent<PlayerSprint>();
        _health = GetComponent<PlayerHealth>();
        _mover = GetComponent<PlayerMover>();
        _body = GetComponent<Rigidbody>();
        CacheLayers();
    }

    public void Bind(WeaponTrial trial, RuntimeAnimatorController controller)
    {
        _trial = trial;
        rangedVisual.SetActive(false);
        meleeVisual.SetActive(false);
        animator.runtimeAnimatorController = controller;
        CacheLayers();
        _trial.Bind(animator, rangedVisual.transform.parent);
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
        bool moving = local.sqrMagnitude > movementThreshold * movementThreshold;
        Vector3 input = moving
            ? local.normalized * (_sprint.IsSprinting ? 2f : 1f) : Vector3.zero;
        float rate = moving ? _mover.HitSpeedMultiplier : 1f;
        if (_trial && moving) rate = _trial.MoveRate(local.magnitude, _sprint.IsSprinting);
        animator.SetFloat(MoveRate, rate);
        animator.SetFloat(MoveX, input.x, directionDamping, Time.deltaTime);
        animator.SetFloat(MoveZ, input.z, directionDamping, Time.deltaTime);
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
        Attack(Fire, _weapons.Ranged);
    }
    private void OnSwing(float range, float angle)
    {
        if (!_trial) Attack(Swing, _weapons.Melee);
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
        animator.Play(data.dodgeType == DodgeType.Dash ? Dash : Roll, _dodgeLayer, 0f);
    }

    private void EndDodge() => animator.SetLayerWeight(_dodgeLayer, 0f);
}
