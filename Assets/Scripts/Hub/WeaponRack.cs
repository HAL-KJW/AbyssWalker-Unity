using UnityEngine;

/// <summary>
/// 허브 무기대. E를 누르면 무기 묶음을 해금하고 바로 장착한다.
/// </summary>
public sealed class WeaponRack : Interactable
{
    [SerializeField] private WeaponLoadout loadout;
    [Tooltip("장착 중에는 숨기는 진열 모델")]
    [SerializeField] private GameObject display;
    [SerializeField] private string firstTimeFormat = "{0} 획득";
    [SerializeField] private string equipFormat = "{0} 장착";

    protected override string Label => string.Format(
        GameCore.Instance.Profile.IsUnlocked(loadout) ? equipFormat : firstTimeFormat, loadout.displayName);

    // HubPreview처럼 공용 묶음이 없는 씬에서는 진열만 한다.
    private bool IsEquipped =>
        GameCore.Instance != null && GameCore.Instance.Player.Loadout.Current == loadout;

    private void Start()
    {
        if (GameCore.Instance != null) GameCore.Instance.Player.Loadout.OnChanged += RefreshDisplay;
        RefreshDisplay();
    }

    private void OnDestroy()
    {
        if (GameCore.Instance != null) GameCore.Instance.Player.Loadout.OnChanged -= RefreshDisplay;
    }

    protected override bool CanInteract(GameObject player) => GameCore.Instance != null && !IsEquipped;

    protected override void Interact(GameObject player) => GameCore.Instance.GrantLoadout(loadout);

    private void RefreshDisplay() => display.SetActive(!IsEquipped);
}
