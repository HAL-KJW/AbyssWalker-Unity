using System.Collections.Generic;
using UnityEngine;

// 라이플·카타나 소품과 전용 모션. 기존 플레이어와 무기 슬롯을 그대로 쓴다.
public sealed class WeaponTrial : MonoBehaviour
{
    [SerializeField] private RuntimeAnimatorController controller;
    [SerializeField, Tooltip("라이플·카타나의 Codex/Claude 모션 선택")] private WeaponMotionSet motions;
    [SerializeField] private Transform rifle, muzzle, katana, tip, sheath;
    [SerializeField] private KatanaCombo combo;
    [SerializeField] private BladeTrail trail;
    [SerializeField, Min(0.01f)] private float jogSpeed = 5f, runSpeed = 8f;
    [SerializeField, Min(0f)] private float aimHold = 0.45f;
    [SerializeField, Min(0.01f)] private float lowerTime = 0.23f;

    private static readonly int RifleMove = Animator.StringToHash("Base Layer.Rifle");
    private static readonly int KatanaMove = Animator.StringToHash("Base Layer.Katana");
    private static readonly int AimWeight = Animator.StringToHash("AimWeight");
    private static readonly int Recoil = Animator.StringToHash("Recoil.Rifle_FireUpper");
    private static readonly int ReloadState = Animator.StringToHash("Upper.Rifle_Reload");
    private static readonly int RifleDash = Animator.StringToHash("Dodge.Rifle_Dash");
    private static readonly int KatanaDash = Animator.StringToHash("Dodge.Katana_Dash");
    private static readonly int SheatheDash = Animator.StringToHash("Dodge.Katana_SheatheDash");

    private Animator _animator;
    private WeaponSystem _weapons;
    private int _upper, _recoil, _dodge, _slash;
    private float _aimUntil;
    private bool _ranged;
    private AnimatorOverrideController _clips;
    private WeaponMotionSet.Version _rifleMotion, _katanaMotion;

    // Claude 재장전은 옆으로 달려도 상체를 정면에 둔다.
    public float TorsoWeight => _ranged && _rifleMotion == WeaponMotionSet.Version.Claude ? _animator.GetLayerWeight(_upper) : 0f;

    public bool UsesClaude => (_ranged ? _rifleMotion : _katanaMotion) == WeaponMotionSet.Version.Claude;
    // 온몸을 쓰는 베기 중에는 하체 방향을 따로 돌리지 않는다.
    public float LegWeight => _ranged ? 1f : 1f - _animator.GetLayerWeight(_slash);

    public void Equip(WeaponSystem weapons, WeaponLoadout loadout)
    {
        _weapons = weapons;
        _clips = new AnimatorOverrideController(controller);
        ApplyMotions();
        weapons.GetComponent<PlayerCombatAnimator>().Bind(this, _clips);
        weapons.Ranged.AnimatedMuzzle = muzzle;
        weapons.Ranged.OnLaunched += Flash;
        weapons.Melee.Sequence = combo;
        weapons.EquipPair(loadout.ranged, loadout.melee);
    }

    // 손에 붙인 소품까지 치우고 기본 모션으로 되돌린다.
    public void Unequip()
    {
        gameObject.SetActive(false); // 진행 중인 베기를 먼저 멈춘다
        _weapons.Ranged.OnLaunched -= Flash;
        _weapons.Ranged.AnimatedMuzzle = null;
        _weapons.Melee.Sequence = null;
        foreach (Transform prop in new[] { rifle, katana, sheath })
        {
            prop.gameObject.SetActive(false);
            Destroy(prop.gameObject);
        }
        _weapons.GetComponent<PlayerCombatAnimator>().Unbind();
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (_weapons && _weapons.Ranged) _weapons.Ranged.OnLaunched -= Flash;
        if (_clips) Destroy(_clips);
    }

    // 상태와 재생 위치는 그대로 두고 클립만 바꾼다.
    private void ApplyMotions()
    {
        if (!motions) return;
        _rifleMotion = motions.Rifle;
        _katanaMotion = motions.Katana;
        var clips = new List<KeyValuePair<AnimationClip, AnimationClip>>(_clips.overridesCount);
        _clips.GetOverrides(clips);
        motions.Fill(clips);
        _clips.ApplyOverrides(clips);
    }

    public void Bind(Animator animator, Transform rightHand)
    {
        _animator = animator;
        _upper = animator.GetLayerIndex("Upper");
        _recoil = animator.GetLayerIndex("Recoil");
        _slash = animator.GetLayerIndex("Slash");
        _dodge = animator.GetLayerIndex("Dodge");
        rifle.SetParent(rightHand, false);
        katana.SetParent(rightHand, false);
        foreach (Transform bone in animator.GetComponentsInChildren<Transform>(true))
        {
            if (bone.name != "LeftHand") continue;
            sheath.SetParent(bone, false);
            break;
        }
        trail.Bind(katana, tip);
        combo.Bind(_weapons, animator, trail);
    }

    public void Show(bool ranged)
    {
        _ranged = ranged;
        rifle.gameObject.SetActive(ranged);
        katana.gameObject.SetActive(!ranged);
        sheath.gameObject.SetActive(!ranged);
        _animator.SetLayerWeight(_upper, 0f);
        _animator.SetLayerWeight(_recoil, 0f);
        _aimUntil = 0f;
        _weapons.Ranged.TrackMuzzle = false;
        _animator.SetFloat(AimWeight, 0f);
        _animator.Play(ranged ? RifleMove : KatanaMove, 0, 0f);
    }

    private void Update()
    {
        if (motions && (motions.Rifle != _rifleMotion || motions.Katana != _katanaMotion)) ApplyMotions();
        if (!_ranged || Time.time <= _aimUntil) return;
        _weapons.Ranged.TrackMuzzle = false;
        float weight = _animator.GetFloat(AimWeight);
        if (weight > 0f) _animator.SetFloat(AimWeight, Mathf.MoveTowards(weight, 0f, Time.deltaTime / lowerTime));
    }

    public float MoveRate(float speed, bool running) => speed / (running ? runSpeed : jogSpeed);

    public void Fire()
    {
        _aimUntil = Time.time + aimHold;
        _weapons.Ranged.TrackMuzzle = true;
        _animator.SetFloat(AimWeight, 1f);
        _animator.SetLayerWeight(_recoil, 1f);
        _animator.Play(Recoil, _recoil, 0f);
    }

    private void Flash(Bullet bullet) => trail.Flash(bullet.transform.position, bullet.transform.forward);

    public void Reload(bool active)
    {
        _animator.SetLayerWeight(_upper, active ? 1f : 0f);
        if (!active) return;
        _animator.SetLayerWeight(_recoil, 0f);
        _animator.Play(ReloadState, _upper, 0f);
    }

    public void Dodge()
    {
        _weapons.Ranged.TrackMuzzle = false;
        int state = _ranged ? RifleDash : combo.CanSheatheDash ? SheatheDash : KatanaDash;
        CancelAction();
        _animator.Play(state, _dodge, 0f);
    }

    public void CancelAction() => combo.Cancel();
}
