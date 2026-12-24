using UnityEngine;

public class HubHall : MonoBehaviour
{
    [SerializeField] private Transform playerSpawn;
    [Tooltip("던전 기준 대홀 방향")]
    [SerializeField] private float yaw = 45f;

    public Transform PlayerSpawn => playerSpawn;
    public Quaternion Rotation => Quaternion.Euler(0f, yaw, 0f);
}
