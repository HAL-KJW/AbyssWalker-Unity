using UnityEngine;

/// <summary>
/// 단검 교체 스킬: 앞으로 파고들며 찌르기, 다음 1타 강화
/// </summary>
[CreateAssetMenu(fileName = "ShadowStab", menuName = "Weapon/Swap Skill/Shadow Stab")]
public class ShadowStabSkill : SwapSkill
{
    [SerializeField] private float dashDistance = 3f;
    [SerializeField] private float damageMultiplier = 1.5f;
    [SerializeField] private float nextHitMultiplier = 2f; // 다음 근접 1타 치명타 배율

    public override void Execute(in SwapSkillContext context)
    {
        if (context.Weapon is not MeleeWeapon melee) return;

        Blink(context.Owner, context.Owner.forward, dashDistance);
        melee.StrikeFree(damageMultiplier);
        melee.SetNextHitMultiplier(nextHitMultiplier);
    }
}
