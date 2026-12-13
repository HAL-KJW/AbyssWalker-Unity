using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 방 출구 문. 위에 다음 방 보상을 표시하고, 열린 뒤 플레이어가 지나가면 알림
/// </summary>
[RequireComponent(typeof(RoomDoor), typeof(Collider))]
public class RoomExit : MonoBehaviour
{
    [Tooltip("문 위 보상 표시 (전체)")]
    [SerializeField] private GameObject label;
    [SerializeField] private Text labelText;
    [SerializeField] private Image labelIcon;
    [Tooltip("다음 방 보상이 없을 때 표시 (예: 마지막 문)")]
    [SerializeField] private string noRewardText = "출구";
    [SerializeField] private string bossText = "보스";

    private RoomDoor _door;
    public RoomDoor Door => _door != null ? _door : (_door = GetComponent<RoomDoor>());
    public RewardData NextReward { get; private set; }
    public bool IsUsed { get; private set; } = true;

    public event Action<RoomExit> Entered;

    /// <summary>
    /// 던전이 정해주는 다음 방 보상. used=false면 쓰지 않는 문 (닫힌 채로 숨김)
    /// </summary>
    public void Setup(bool used, RewardData nextReward, bool leadsToBoss = false)
    {
        IsUsed = used;
        NextReward = nextReward;
        label.SetActive(used);
        if (!used) return;

        labelText.text = nextReward != null ? nextReward.displayName : leadsToBoss ? bossText : noRewardText;
        labelIcon.enabled = nextReward != null;
        Color color = nextReward != null ? nextReward.color : Color.white;
        labelText.color = color;
        labelIcon.sprite = nextReward != null ? nextReward.icon : null;
        labelIcon.color = color;
    }

    // 문 뒤쪽 트리거 (같은 오브젝트의 트리거 콜라이더)
    private void OnTriggerEnter(Collider other)
    {
        if (IsUsed && Door.IsOpen && other.CompareTag("Player")) Entered?.Invoke(this);
    }
}
