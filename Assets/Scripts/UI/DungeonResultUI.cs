using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 사망 / 던전 클리어 결과 화면. 버튼을 누르면 스테이지가 정한 곳으로 이동 (런 데이터 초기화)
/// </summary>
public class DungeonResultUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Text titleText;
    [SerializeField] private Text detailText;
    [SerializeField] private Button restartButton;
    [SerializeField] private Text restartText;

    [Header("문구")]
    [SerializeField] private string deathTitle = "사망";
    [SerializeField] private string clearTitle = "던전 클리어";
    [Tooltip("{0} 도달한 방, {1} 전체 방")]
    [SerializeField] private string detailFormat = "도달한 방  {0} / {1}";

    private void Awake()
    {
        panel.SetActive(false);
        restartButton.onClick.AddListener(() => GameCore.Instance.Travel(GameCore.Instance.Stage.deathDestination));
    }

    private void Start() => GameManager.Instance.OnStateChanged += HandleState; // GameManager Awake 이후
    private void OnDestroy()
    {
        if (GameManager.Instance != null) GameManager.Instance.OnStateChanged -= HandleState;
    }

    private void HandleState(GameState state)
    {
        if (state != GameState.GameOver && state != GameState.Cleared)
        {
            panel.SetActive(false);
            return;
        }

        var dungeon = DungeonManager.Instance;
        restartText.text = GameCore.Instance.Stage.deathButtonText;
        titleText.text = state == GameState.Cleared ? clearTitle : deathTitle;
        detailText.text = dungeon != null
            ? string.Format(detailFormat, dungeon.RoomIndex + 1, dungeon.TotalRooms) : string.Empty; // 허브에는 던전이 없다
        panel.SetActive(true);
    }
}
