using System;
using UnityEngine;

/// <summary>
/// 방 클리어 보상 오브젝트. 가까이서 E를 누르면 3택 UI 요청
/// </summary>
[RequireComponent(typeof(Collider))]
public class RewardPickup : MonoBehaviour
{
    [SerializeField] private UpgradePool pool;
    [Tooltip("가까이 가면 보이는 안내 (E)")]
    [SerializeField] private GameObject prompt;

    /// <summary>
    /// 3택 UI가 받는 요청 (풀, 받는 플레이어)
    /// </summary>
    public static event Action<UpgradePool, PlayerUpgrades> Requested;

    private InputReader _input;
    private PlayerUpgrades _player;

    private void OnEnable()
    {
        if (prompt != null) prompt.SetActive(false);
    }

    private void OnDisable() => Unbind();

    private void OnTriggerEnter(Collider other)
    {
        var rb = other.attachedRigidbody;
        if (rb == null || !rb.TryGetComponent(out PlayerUpgrades player)) return;

        Unbind();
        _player = player;
        _input = rb.GetComponent<InputReader>();
        _input.OnInteractPressed += Interact;
        if (prompt != null) prompt.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        var rb = other.attachedRigidbody;
        if (rb != null && _player != null && rb.gameObject == _player.gameObject) Unbind();
    }

    private void Interact()
    {
        Requested?.Invoke(pool, _player);
        gameObject.SetActive(false); // 한 번만
    }

    private void Unbind()
    {
        if (_input != null) _input.OnInteractPressed -= Interact;
        _input = null;
        _player = null;
        if (prompt != null) prompt.SetActive(false);
    }
}
