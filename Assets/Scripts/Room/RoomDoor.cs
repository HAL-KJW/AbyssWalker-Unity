using UnityEngine;

/// <summary>
/// 방 문: 닫히면 막는 오브젝트(blocker) 활성화
/// blocker에 NavMeshObstacle(carve)을 달면 적 경로에도 반영됨
/// </summary>
public class RoomDoor : MonoBehaviour
{
    [SerializeField] private GameObject blocker;
    [SerializeField] private bool startOpen = true;

    public bool IsOpen { get; private set; }

    private void Awake() => SetOpen(startOpen);

    public void SetOpen(bool open)
    {
        IsOpen = open;
        blocker.SetActive(!open);
    }
}
