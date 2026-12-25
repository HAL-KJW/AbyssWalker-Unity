using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 가까이서 E를 눌러 쓰는 오브젝트의 공통 부분 (감지, 안내 표시, 입력)
/// </summary>
[RequireComponent(typeof(Collider))]
public abstract class Interactable : MonoBehaviour
{
    [Tooltip("가까이 가면 보이는 안내")]
    [SerializeField] private GameObject prompt;
    [SerializeField] private Text promptText;
    [SerializeField] private string promptFormat = "[E] {0}";

    private InputReader _input;

    /// <summary>안내에 넣을 이름</summary>
    protected abstract string Label { get; }

    protected virtual bool CanInteract(GameObject player) => true;
    protected abstract void Interact(GameObject player);

    protected virtual void OnEnable() => RefreshPrompt();
    protected virtual void OnDisable() => Unbind();

    private void OnTriggerEnter(Collider other)
    {
        if (!IsPlayerBody(other) || !other.TryGetComponent(out InputReader input)) return;
        Unbind();
        _input = input;
        _input.OnInteractPressed += HandlePressed;
        RefreshPrompt();
    }

    private void OnTriggerExit(Collider other)
    {
        if (_input != null && other.gameObject == _input.gameObject) Unbind();
    }

    // 손에 든 소품의 콜라이더는 빼고 몸통만 센다.
    private static bool IsPlayerBody(Collider other) =>
        other.attachedRigidbody != null && other.gameObject == other.attachedRigidbody.gameObject;

    private void HandlePressed()
    {
        var game = GameManager.Instance;
        if (game != null && game.CurrentState != GameState.Playing) return;

        GameObject player = _input.gameObject;
        if (!CanInteract(player)) return;
        Interact(player);
        RefreshPrompt();
    }

    private void RefreshPrompt()
    {
        if (prompt == null) return;
        bool show = _input != null && CanInteract(_input.gameObject);
        prompt.SetActive(show);
        if (show && promptText != null) promptText.text = string.Format(promptFormat, Label);
    }

    private void Unbind()
    {
        if (_input != null) _input.OnInteractPressed -= HandlePressed;
        _input = null;
        if (prompt != null) prompt.SetActive(false);
    }
}
