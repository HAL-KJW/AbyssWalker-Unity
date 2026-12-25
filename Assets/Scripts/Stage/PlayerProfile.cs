using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 사망해도 남는 데이터 (해금, 장착 장비, 영구 성장). 런 데이터는 PlayerRun이 관리한다.
/// 지금은 실행 중에만 유지한다. 저장 기능은 이 클래스를 파일로 옮기면 된다.
/// </summary>
[Serializable]
public sealed class PlayerProfile
{
    [Tooltip("허브에서 고른 장비. 비우면 기본 권총·단검")]
    [SerializeField] private WeaponLoadout equipped;
    [SerializeField] private List<WeaponLoadout> unlocked = new();
    [Tooltip("새 런마다 다시 적용할 강화. 같은 강화를 여러 번 넣으면 중첩된다.")]
    [SerializeField] private List<UpgradeData> permanentUpgrades = new();

    public WeaponLoadout Equipped => equipped;
    public IReadOnlyList<UpgradeData> PermanentUpgrades => permanentUpgrades;

    public bool IsUnlocked(WeaponLoadout loadout) => unlocked.Contains(loadout);

    public void Equip(WeaponLoadout loadout)
    {
        if (!unlocked.Contains(loadout)) unlocked.Add(loadout);
        Select(loadout);
    }

    /// <summary>해금은 바꾸지 않고 다음 런에 들 장비만 정한다. null이면 기본 장비.</summary>
    public void Select(WeaponLoadout loadout) => equipped = loadout;

    public void AddPermanentUpgrade(UpgradeData upgrade) => permanentUpgrades.Add(upgrade);
}
