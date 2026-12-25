using UnityEngine;

/// <summary>
/// 허브의 던전 포탈. E를 누르면 연결된 스테이지로 이동한다.
/// </summary>
public sealed class StagePortal : Interactable
{
    [SerializeField] private StageData destination;

    protected override string Label => destination.displayName;
    protected override bool CanInteract(GameObject player) =>
        GameCore.Instance != null && !GameCore.Instance.IsTraveling; // HubPreview에는 공용 묶음이 없다
    protected override void Interact(GameObject player) => GameCore.Instance.Travel(destination);
}
