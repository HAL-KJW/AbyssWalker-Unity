using System;
using UnityEngine;

/// <summary>
/// 강화 3택 보상
/// </summary>
[CreateAssetMenu(menuName = "AbyssWalker/Reward/Upgrade", fileName = "Reward_Upgrade")]
public class UpgradeReward : RewardData
{
    [SerializeField] private UpgradePool pool;

    /// <summary>
    /// 3택 UI가 받는 요청 (풀, 받는 플레이어)
    /// </summary>
    public static event Action<UpgradePool, PlayerUpgrades> Requested;

    public override void Claim(PlayerUpgrades player) => Requested?.Invoke(pool, player);
}
