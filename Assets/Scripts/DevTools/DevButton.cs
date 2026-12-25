#if UNITY_EDITOR || DEBUG
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 개발자 메뉴 버튼 하나. 켜짐 여부와 사용 가능 여부를 조건식으로 받는다.
/// </summary>
public sealed class DevButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image background;
    [SerializeField] private Text label;
    [SerializeField] private Color offColor = new(0.2f, 0.22f, 0.27f);
    [SerializeField] private Color onColor = new(0.16f, 0.5f, 0.42f);

    private Func<string> _label;
    private Func<bool> _isOn;
    private Func<bool> _canUse;

    public void Setup(Func<string> text, Action click, Func<bool> isOn, Func<bool> canUse)
    {
        _label = text;
        _isOn = isOn;
        _canUse = canUse;
        button.onClick.AddListener(() =>
        {
            // 선택된 채로 두면 Space(회피)가 버튼을 다시 누른다.
            EventSystem.current.SetSelectedGameObject(null);
            click();
        });
    }

    public void Refresh()
    {
        label.text = _label();
        background.color = _isOn != null && _isOn() ? onColor : offColor;
        button.interactable = _canUse == null || _canUse();
    }
}
#endif
