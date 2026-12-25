using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 보상으로 나올 강화 목록 + 희귀도 확률
/// </summary>
[CreateAssetMenu(menuName = "AbyssWalker/Upgrade/Pool", fileName = "UpgradePool_")]
public class UpgradePool : ScriptableObject
{
    [SerializeField] private UpgradeData[] upgrades;
    [Tooltip("희귀도별 가중치 (일반, 희귀, 영웅 순)")]
    [SerializeField] private float[] rarityWeights = { 70f, 25f, 5f };

    public IReadOnlyList<UpgradeData> Upgrades => upgrades;

    private readonly List<UpgradeData> _candidates = new List<UpgradeData>();

    /// <summary>
    /// 받을 수 있는 강화 중 count개를 중복 없이 뽑아 result에 담음
    /// </summary>
    public void Roll(PlayerUpgrades owner, int count, List<UpgradeData> result)
    {
        result.Clear();
        _candidates.Clear();
        foreach (var u in upgrades)
            if (u != null && owner.CanReceive(u)) _candidates.Add(u);

        while (result.Count < count && _candidates.Count > 0)
        {
            int index = PickWeighted();
            result.Add(_candidates[index]);
            _candidates.RemoveAt(index);
        }
    }

    private int PickWeighted()
    {
        float total = 0f;
        foreach (var u in _candidates) total += Weight(u);

        float r = Random.value * total;
        for (int i = 0; i < _candidates.Count; i++)
        {
            r -= Weight(_candidates[i]);
            if (r <= 0f) return i;
        }
        return _candidates.Count - 1;
    }

    private float Weight(UpgradeData u)
    {
        int i = (int)u.rarity;
        return i < rarityWeights.Length ? Mathf.Max(0.0001f, rarityWeights[i]) : 1f;
    }
}
