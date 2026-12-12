using UnityEngine;

/// <summary>
/// 방 보상 종류 (문 위 표시 + 획득 효과). 새 보상은 상속해서 추가
/// </summary>
public abstract class RewardData : ScriptableObject
{
    [Header("표시")]
    public string displayName;
    [Tooltip("문 위·보상 오브젝트에 표시할 아이콘 (비우면 색만)")]
    public Sprite icon;
    public Color color = Color.white;

    /// <summary>
    /// 플레이어가 보상을 집었을 때
    /// </summary>
    public abstract void Claim(PlayerUpgrades player);
}
