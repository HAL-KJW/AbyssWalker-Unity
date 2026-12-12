using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 보상 3택 화면. 열리면 게임 일시정지, 고르면 적용 후 재개
/// </summary>
public class RewardSelectionUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private UpgradeCard[] cards;
    [Tooltip("희귀도별 색 (일반, 희귀, 영웅 순)")]
    [SerializeField] private Color[] rarityColors = { new Color(0.8f, 0.8f, 0.8f), new Color(0.3f, 0.6f, 1f), new Color(0.8f, 0.4f, 1f) };
    [Tooltip("희귀도별 이름 (일반, 희귀, 영웅 순)")]
    [SerializeField] private string[] rarityNames = { "일반", "희귀", "영웅" };

    private readonly List<UpgradeData> _rolled = new List<UpgradeData>();
    private PlayerUpgrades _player;

    private void Awake() => panel.SetActive(false);
    private void OnEnable() => UpgradeReward.Requested += Open;
    private void OnDisable() => UpgradeReward.Requested -= Open;

    private void Open(UpgradePool pool, PlayerUpgrades player)
    {
        _player = player;
        pool.Roll(player, cards.Length, _rolled);
        if (_rolled.Count == 0) return; // 받을 강화가 없음

        for (int i = 0; i < cards.Length; i++)
        {
            if (i < _rolled.Count)
            {
                int r = (int)_rolled[i].rarity;
                cards[i].Set(_rolled[i], rarityColors[r], rarityNames[r], Select);
            }
            else cards[i].gameObject.SetActive(false);
        }

        panel.SetActive(true);
        GameManager.Instance.SetState(GameState.Reward);
    }

    private void Select(UpgradeData upgrade)
    {
        _player.Acquire(upgrade);
        panel.SetActive(false);
        GameManager.Instance.ResumeGame();
    }
}
