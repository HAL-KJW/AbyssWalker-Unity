using UnityEngine;

/// <summary>
/// 플레이어가 들어오면 방 전투 시작
/// </summary>
[RequireComponent(typeof(Collider))]
public class RoomEntryTrigger : MonoBehaviour
{
    [SerializeField] private RoomController room;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) room.Begin();
    }
}
