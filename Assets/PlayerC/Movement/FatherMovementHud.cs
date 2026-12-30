using UnityEngine;
using UnityEngine.UI;

public sealed class FatherMovementHud : MonoBehaviour
{
    [SerializeField] private FatherMovement player;
    [SerializeField] private Image[] gauges;
    [SerializeField] private GameObject protectedLabel;
    [SerializeField] private Color ready, charging;

    private void LateUpdate()
    {
        for (int i = 0; i < gauges.Length; i++)
        {
            bool full = i < player.Charges;
            gauges[i].fillAmount = full ? 1f : i == player.Charges ? player.Refill : 0;
            gauges[i].color = full ? ready : charging;
        }
        if (protectedLabel.activeSelf != player.Invulnerable)
            protectedLabel.SetActive(player.Invulnerable);
    }
}
