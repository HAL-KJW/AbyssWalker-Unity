using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 튜토리얼 보스 모션 연동 (모델 오브젝트에 붙임)
/// 패턴·타수·페이즈별 단계는 TutorialBossAttack.OnMotion으로 받아 클립을 고른다
/// 클립을 단계 시간에 맞춰 재생 속도를 바꿔 타격 프레임과 판정을 맞춘다
/// </summary>
public class TutorialBossAnimator : EnemyAnimator
{
    [Serializable]
    private struct MotionState
    {
        public TutorialBossAttack.Motion motion;
        [Tooltip("재생할 Animator 상태 (클립과 같은 이름)")]
        public string state;
        [Tooltip("이 단계 뒤 회복 상태에서 재생할 상태 (비우면 현재 모션 유지)")]
        public string recoverState;
    }

    [Header("보스 단계 → 상태")]
    [SerializeField] private MotionState[] motions =
    {
        M(TutorialBossAttack.Motion.SlamWindup, "Slam_Windup"),
        M(TutorialBossAttack.Motion.SlamReWindup, "Slam_ReWindup"),
        M(TutorialBossAttack.Motion.SlamHeavyWindup, "Slam_HeavyWindup"),
        M(TutorialBossAttack.Motion.SlamStrike, "Slam_Strike", "Slam_Recover"),
        M(TutorialBossAttack.Motion.SlamHeavyStrike, "Slam_HeavyStrike", "Slam_HeavyRecover"),
        M(TutorialBossAttack.Motion.SweepWindup, "Sweep_Windup"),
        M(TutorialBossAttack.Motion.SweepReverseWindup, "Sweep_ReverseWindup"),
        M(TutorialBossAttack.Motion.SweepSpin, "Sweep_Spin", "Sweep_Recover"),
        M(TutorialBossAttack.Motion.SweepReverseSpin, "Sweep_ReverseSpin", "Sweep_ReverseRecover"),
        M(TutorialBossAttack.Motion.ChargeWindup, "Charge_Windup"),
        M(TutorialBossAttack.Motion.ChargeReWindup, "Charge_ReWindup"),
        M(TutorialBossAttack.Motion.ChargeRun, "Charge_Run"),
        M(TutorialBossAttack.Motion.ChargeStop, "Charge_Stop", "Charge_Recover"),
        M(TutorialBossAttack.Motion.ChargeCrash, "Charge_Crash", "Charge_GetUp"),
        M(TutorialBossAttack.Motion.LeapWindup, "Leap_Windup"),
        M(TutorialBossAttack.Motion.LeapAir, "Leap_Air"),
        M(TutorialBossAttack.Motion.LeapLand, "Leap_Land", "Leap_Recover"),
        M(TutorialBossAttack.Motion.LeapLandShock, "Leap_LandShock", "Leap_Recover"),
        M(TutorialBossAttack.Motion.Enrage, "Enrage"),
    };

    [Header("2페이즈")]
    [SerializeField] private string locomotionP2State = "Locomotion_P2";
    [Tooltip("계단 덮어쓰기 레이어 (Stairs_P2 재생)")]
    [SerializeField] private int stairsLayer = 1;
    [Tooltip("계단 레이어 가중치가 0↔1로 바뀌는 시간(초)")]
    [SerializeField, Min(0.01f)] private float stairsBlendTime = 0.25f;
    [Tooltip("계단을 스스로 움직이는 상태. 이 상태에서는 계단 덮어쓰기를 끈다")]
    [SerializeField] private string[] stairsOwnStates =
        { "Slam_HeavyWindup", "Slam_HeavyStrike", "Slam_HeavyRecover", "Leap_LandShock", "Enrage", "Death" };

    private static MotionState M(TutorialBossAttack.Motion m, string state, string recover = "") =>
        new MotionState { motion = m, state = state, recoverState = recover };

    private TutorialBossAttack _boss;
    private readonly Dictionary<TutorialBossAttack.Motion, int> _index = new();
    private readonly Dictionary<int, float> _clipLength = new();
    private readonly HashSet<int> _stairsOwn = new();
    private int _locomotionP2Hash;
    private int _last = -1;
    private float _stairsWeight, _stairsTarget;

    protected override int LocomotionHash => _boss.Enhanced ? _locomotionP2Hash : base.LocomotionHash;

    protected override void Awake()
    {
        base.Awake();
        _boss = GetComponentInParent<TutorialBossAttack>();
        _locomotionP2Hash = Animator.StringToHash(locomotionP2State);
        for (int i = 0; i < motions.Length; i++) _index[motions[i].motion] = i;
        // 상태 이름 = 클립 이름 규칙으로 클립 길이를 한 번만 모아 둔다
        foreach (var clip in Anim.runtimeAnimatorController.animationClips)
            _clipLength[Animator.StringToHash(clip.name)] = clip.length;
        foreach (var state in stairsOwnStates) _stairsOwn.Add(Animator.StringToHash(state));
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        _boss.OnMotion += HandleMotion;
        _last = -1;
        _stairsWeight = _stairsTarget = 0f;
        Anim.SetLayerWeight(stairsLayer, 0f);
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        _boss.OnMotion -= HandleMotion;
    }

    private void LateUpdate()
    {
        if (Mathf.Approximately(_stairsWeight, _stairsTarget)) return;
        _stairsWeight = Mathf.MoveTowards(_stairsWeight, _stairsTarget, Time.deltaTime / stairsBlendTime);
        Anim.SetLayerWeight(stairsLayer, _stairsWeight);
    }

    private void HandleMotion(TutorialBossAttack.Motion motion, float duration)
    {
        if (!_index.TryGetValue(motion, out int i)) return;
        _last = i;
        PlayTimed(motions[i].state, duration);
    }

    protected override void HandleStateChanged(EnemyController.State state)
    {
        switch (state)
        {
            // 예고·공격 시작은 보스 단계 이벤트가 처리
            case EnemyController.State.Windup:
            case EnemyController.State.Attack:
                return;

            case EnemyController.State.Recover:
                // 회복 상태가 비었으면 (포효 등) 현재 모션을 이어서 재생
                if (_last >= 0 && !string.IsNullOrEmpty(motions[_last].recoverState))
                    PlayTimed(motions[_last].recoverState, Controller.StateDuration);
                return;

            case EnemyController.State.Dead:
                SetStairs(Animator.StringToHash("Death"));
                break;

            default:
                _last = -1;
                SetStairs(LocomotionHash);
                break;
        }
        base.HandleStateChanged(state);
    }

    // 클립 길이를 단계 시간에 맞춘다 (0이면 원래 속도)
    private void PlayTimed(string state, float duration)
    {
        int hash = Animator.StringToHash(state);
        float length = _clipLength.TryGetValue(hash, out float l) ? l : duration;
        SetAttackSpeed(length, duration > 0f ? duration : length);
        // 같은 상태 연타는 블렌드가 안 되므로 처음부터 재생
        if (Anim.GetCurrentAnimatorStateInfo(0).shortNameHash == hash) Anim.Play(hash, 0, 0f);
        else Anim.CrossFadeInFixedTime(hash, CrossFade, 0, 0f);
        SetStairs(hash);
    }

    // 2페이즈에는 계단을 벌린 덮어쓰기 레이어를 켠다 (계단을 직접 움직이는 상태는 제외)
    private void SetStairs(int stateHash) => _stairsTarget = _boss.Enhanced && !_stairsOwn.Contains(stateHash) ? 1f : 0f;
}
