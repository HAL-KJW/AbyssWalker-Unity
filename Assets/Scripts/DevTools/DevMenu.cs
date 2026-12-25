#if UNITY_EDITOR || DEBUG
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// 개발자 메뉴 창. 에디터와 개발 빌드에만 있다.
/// 기능은 DevSection을 상속해 Sections 아래에 추가한다.
/// </summary>
public sealed class DevMenu : MonoBehaviour
{
    [SerializeField] private Key toggleKey = Key.F1;
    [SerializeField] private DevMenuData data;
    [SerializeField] private RectTransform panel;
    [SerializeField] private Text title;
    [Tooltip("{0} 여닫는 키")]
    [SerializeField] private string titleFormat = "개발자 메뉴  ({0} 닫기)";
    [Tooltip("열려 있는 동안 버튼 상태를 다시 확인하는 간격(초)")]
    [SerializeField, Min(0.02f)] private float refreshInterval = 0.2f;

    private DevSection[] _sections;
    private InputReader _input;
    private float _nextRefresh;

    private bool IsOpen => panel.gameObject.activeSelf;

    private void Start()
    {
        GameCore core = GameCore.Instance;
        _input = core.Player.Input;
        title.text = string.Format(titleFormat, toggleKey);
        _sections = panel.GetComponentsInChildren<DevSection>(true);
        foreach (DevSection section in _sections) section.Setup(core, data, Refresh);
        panel.gameObject.SetActive(false);
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (toggleKey != Key.None && keyboard != null && keyboard[toggleKey].wasPressedThisFrame) Toggle();
        if (!IsOpen) return;

        // 버튼을 누를 때 총이 나가지 않게 한다.
        _input.IsAttackBlocked = InputReader.TryReadMousePosition(out Vector2 mouse)
            && RectTransformUtility.RectangleContainsScreenPoint(panel, mouse);
        if (Time.unscaledTime >= _nextRefresh) Refresh();
    }

    private void Toggle()
    {
        panel.gameObject.SetActive(!IsOpen);
        _input.IsAttackBlocked = false;
        if (IsOpen) Refresh();
    }

    private void Refresh()
    {
        _nextRefresh = Time.unscaledTime + refreshInterval;
        foreach (DevSection section in _sections) section.Refresh();
    }
}
#endif
