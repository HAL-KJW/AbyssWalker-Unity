using UnityEngine;

/// <summary>
/// 권총 교체 스킬: 뒤로 물러나며 연발
/// </summary>
[CreateAssetMenu(fileName = "BackstepShot", menuName = "Weapon/Swap Skill/Backstep Shot")]
public class BackstepShotSkill : SwapSkill
{
    [SerializeField] private float backstepDistance = 2f;
    [SerializeField] private int shotCount = 2;
    [SerializeField] private float shotInterval = 0.1f;

    public override void Execute(in SwapSkillContext context)
    {
        if (context.Weapon is not RangedWeapon ranged) return;

        Blink(context.Owner, -context.Owner.forward, backstepDistance);
        ranged.FireBurst(shotCount, shotInterval);
    }
}
