using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 3택 카드 한 장
/// </summary>
public class UpgradeCard : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Text nameText;
    [SerializeField] private Text descriptionText;
    [SerializeField] private Text rarityText;
    [SerializeField] private Image icon;
    [Tooltip("희귀도 색이 들어가는 테두리")]
    [SerializeField] private Image frame;

    private UpgradeData _data;
    private Action<UpgradeData> _onSelected;

    private void Awake() => button.onClick.AddListener(() => _onSelected?.Invoke(_data));

    public void Set(UpgradeData data, Color rarityColor, string rarityName, Action<UpgradeData> onSelected)
    {
        _data = data;
        _onSelected = onSelected;
        nameText.text = data.displayName;
        descriptionText.text = data.description;
        rarityText.text = rarityName;
        rarityText.color = rarityColor;
        frame.color = rarityColor;
        icon.sprite = data.icon;
        icon.enabled = data.icon != null;
        gameObject.SetActive(true);
    }
}
