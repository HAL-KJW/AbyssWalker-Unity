using UnityEngine;

// 이동과 판정은 장착 중인 카타나의 동작 시간에 맞춘다.
[CreateAssetMenu(fileName = "KatanaDraw", menuName = "Weapon/Swap Skill/Katana Draw")]
public sealed class KatanaDrawSkill : SwapSkill
{
    [SerializeField] private KatanaSwapMotion motion;
    [SerializeField, Min(0f), InspectorName("순보 거리 (m)")] private float distance = 3f;
    [SerializeField, Min(0.05f), InspectorName("순보 시간 (초)")] private float duration = 0.16f;
    [SerializeField, Min(0.01f)] private float hitRadius = 0.65f;
    [SerializeField] private LayerMask ground;
    [SerializeField, Min(0.01f)] private float groundTolerance = 0.18f;
    [SerializeField, Min(0.01f)] private float probeSpacing = 0.15f;
    [SerializeField, Min(0f)] private float clearance = 0.03f;

    public KatanaSwapMotion Motion => motion;
    public float Distance => distance;
    public float Duration => duration;
    public float HitRadius => hitRadius;
    public int Ground => ground;
    public float GroundTolerance => groundTolerance;
    public float ProbeSpacing => probeSpacing;
    public float Clearance => clearance;

    // 순보 구간만 압축하고 마무리와 납도는 원래 길이를 유지한다.
    public float ClipTime(float seconds) => seconds < duration
        ? motion.DashEnd * (seconds / duration)
        : motion.DashEnd + (seconds - duration);

    public override void Execute(in SwapSkillContext context)
    {
        if (context.Weapon is MeleeWeapon { Sequence: KatanaCombo combo } && motion && motion.IsReady)
            combo.BeginDraw(this);
    }
}
