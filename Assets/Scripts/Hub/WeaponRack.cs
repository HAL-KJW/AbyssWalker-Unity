using UnityEngine;

/// <summary>
/// 허브 무기대. E를 누르면 무기 묶음을 지급하고 바로 장착한다.
/// </summary>
public sealed class WeaponRack : Interactable
{
    [SerializeField] private WeaponLoadout loadout;
    [Tooltip("지급하면 사라지는 진열 모델")]
    [SerializeField] private GameObject display;

    protected override string Label => loadout.displayName;

    protected override bool CanInteract(GameObject player) =>
        player.TryGetComponent(out PlayerLoadout equipment) && equipment.Current != loadout;

    protected override void Interact(GameObject player)
    {
        if (player.GetComponent<PlayerLoadout>().TryEquip(loadout)) display.SetActive(false);
    }
}
