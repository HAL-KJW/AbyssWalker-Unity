using UnityEngine;

/// <summary>
/// 방 클리어 보상 오브젝트. 가까이서 E를 누르면 보상 획득
/// </summary>
public class RewardPickup : Interactable
{
    [Tooltip("던전에서 정해주지 않을 때 쓰는 기본 보상")]
    [SerializeField] private RewardData reward;

    public RewardData Reward => reward;
    protected override string Label => reward != null ? reward.displayName : string.Empty;

    public void SetReward(RewardData value) => reward = value;

    protected override void Interact(GameObject player)
    {
        gameObject.SetActive(false); // 한 번만
        if (reward != null) reward.Claim(player.GetComponent<PlayerUpgrades>());
    }
}
