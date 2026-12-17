using UnityEngine;

/// <summary>
/// 권총 교체 시 강화탄을 쏘고 잠시 연사 속도를 높인다.
/// </summary>
[CreateAssetMenu(fileName = "QuickDraw", menuName = "Weapon/Swap Skill/Quick Draw")]
public class QuickDrawSkill : SwapSkill
{
    [SerializeField, Min(0f)] private float damageMultiplier = 1.5f;
    [SerializeField, Min(1f)] private float fireRateMultiplier = 1.2f;
    [SerializeField, Min(0f)] private float duration = 2f;

    [SerializeField] private Gradient trailColor;

    public override void Execute(in SwapSkillContext context)
    {
        if (context.Weapon is RangedWeapon ranged)
            ranged.FireSwapShot(damageMultiplier, fireRateMultiplier, duration, trailColor);
    }
}
