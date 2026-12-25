#if UNITY_EDITOR || DEBUG
using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 개발자 메뉴의 기능 묶음. 새 기능은 상속해서 Build에 버튼을 추가한다.
/// </summary>
public abstract class DevSection : MonoBehaviour
{
    [SerializeField] private RectTransform content;
    [SerializeField] private DevButton buttonPrefab;

    private readonly List<DevButton> _buttons = new();
    private Action _changed;

    protected GameCore Core { get; private set; }
    protected DevMenuData Data { get; private set; }
    protected static bool IsPlayable =>
        GameManager.Instance.CurrentState is GameState.Playing or GameState.Paused;

    public void Setup(GameCore core, DevMenuData data, Action changed)
    {
        Core = core;
        Data = data;
        _changed = changed;
        Build();
    }

    protected abstract void Build();

    public virtual void Refresh()
    {
        foreach (DevButton button in _buttons) button.Refresh();
    }

    protected void Add(string label, Action click, Func<bool> isOn = null, Func<bool> canUse = null) =>
        Add(() => label, click, isOn, canUse);

    protected void Add(Func<string> label, Action click, Func<bool> isOn = null, Func<bool> canUse = null)
    {
        DevButton button = Instantiate(buttonPrefab, content);
        button.Setup(label, () => { click(); _changed(); }, isOn, canUse);
        _buttons.Add(button);
    }

    protected void ClearButtons()
    {
        foreach (DevButton button in _buttons) Destroy(button.gameObject);
        _buttons.Clear();
    }
}
#endif
