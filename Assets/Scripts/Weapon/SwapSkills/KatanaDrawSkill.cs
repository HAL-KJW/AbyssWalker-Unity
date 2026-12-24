using UnityEngine;

// 이동과 판정은 장착 중인 카타나의 동작 시간에 맞춘다.
[CreateAssetMenu(fileName = "KatanaDraw", menuName = "Weapon/Swap Skill/Katana Draw")]
public sealed class KatanaDrawSkill : SwapSkill
{
    [SerializeField] private KatanaSwapMotion motion;
    [SerializeField, Min(0f)] private float distance = 3f;

    public override void Execute(in SwapSkillContext context)
    {
        if (context.Weapon is MeleeWeapon { Sequence: KatanaCombo combo } && motion && motion.IsReady)
            combo.BeginDraw(motion, distance);
    }
}
