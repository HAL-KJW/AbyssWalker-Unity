using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 체력·스태미나 등 공용 게이지 (Image Filled 사용)
/// </summary>
public class BarUI : MonoBehaviour
{
    [SerializeField] private Image fill;
    [SerializeField] private Text label; // 없어도 됨

    public void SetValue(float current, float max)
    {
        fill.fillAmount = max > 0f ? current / max : 0f;
        if (label != null) label.text = $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";
    }
}
