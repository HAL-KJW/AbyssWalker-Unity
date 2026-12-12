using UnityEngine;

/// <summary>
/// 체력 회복 보상
/// </summary>
[CreateAssetMenu(menuName = "AbyssWalker/Reward/Heal", fileName = "Reward_Heal")]
public class HealReward : RewardData
{
    [Min(1)] [SerializeField] private int amount = 4;

    public override void Claim(PlayerUpgrades player)
    {
        if (player.TryGetComponent(out PlayerHealth health)) health.Heal(amount);
    }
}
