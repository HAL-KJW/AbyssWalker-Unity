using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 방 클리어 보상 오브젝트. 가까이서 E를 누르면 보상 획득
/// </summary>
[RequireComponent(typeof(Collider))]
public class RewardPickup : MonoBehaviour
{
    [Tooltip("던전에서 정해주지 않을 때 쓰는 기본 보상")]
    [SerializeField] private RewardData reward;
    [Tooltip("가까이 가면 보이는 안내")]
    [SerializeField] private GameObject prompt;
    [SerializeField] private Text promptText;
    [SerializeField] private string promptFormat = "[E] {0}";

    private InputReader _input;
    private PlayerUpgrades _player;

    public RewardData Reward => reward;

    public void SetReward(RewardData value)
    {
        reward = value;
        if (promptText != null && reward != null) promptText.text = string.Format(promptFormat, reward.displayName);
    }

    private void Awake() => SetReward(reward);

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
        PlayerUpgrades player = _player;
        gameObject.SetActive(false); // 한 번만 (Unbind 호출됨)
        if (reward != null) reward.Claim(player);
    }

    private void Unbind()
    {
        if (_input != null) _input.OnInteractPressed -= Interact;
        _input = null;
        _player = null;
        if (prompt != null) prompt.SetActive(false);
    }
}
