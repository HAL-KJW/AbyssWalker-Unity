using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 사망 / 던전 클리어 결과 화면. 다시 시작하면 씬을 처음부터 (강화·스탯 초기화)
/// </summary>
public class DungeonResultUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Text titleText;
    [SerializeField] private Text detailText;
    [SerializeField] private Button restartButton;
    [SerializeField] private DungeonManager dungeon;

    [Header("문구")]
    [SerializeField] private string deathTitle = "사망";
    [SerializeField] private string clearTitle = "던전 클리어";
    [Tooltip("{0} 도달한 방, {1} 전체 방")]
    [SerializeField] private string detailFormat = "도달한 방  {0} / {1}";

    private void Awake()
    {
        panel.SetActive(false);
        restartButton.onClick.AddListener(() => GameManager.Instance.ReStartGame());
    }

    private void Start() => GameManager.Instance.OnStateChanged += HandleState; // GameManager Awake 이후
    private void OnDestroy()
    {
        if (GameManager.Instance != null) GameManager.Instance.OnStateChanged -= HandleState;
    }

    private void HandleState(GameState state)
    {
        if (state != GameState.GameOver && state != GameState.Cleared) return;

        titleText.text = state == GameState.Cleared ? clearTitle : deathTitle;
        detailText.text = string.Format(detailFormat, dungeon.RoomIndex + 1, dungeon.TotalRooms);
        panel.SetActive(true);
    }
}
