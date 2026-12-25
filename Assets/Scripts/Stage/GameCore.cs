using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 모든 씬이 함께 쓰는 묶음 (플레이어, 카메라, HUD, 입력, 게임 매니저, 탄환 풀)
/// 처음 연 씬의 StageEntry가 한 번만 만들고, 씬을 옮겨도 유지한다.
/// </summary>
[DefaultExecutionOrder(-900)]
public sealed class GameCore : MonoBehaviour
{
    public static GameCore Instance { get; private set; }

    [SerializeField] private PlayerRun player;
    [SerializeField] private CameraFollower view;
    [SerializeField] private ScreenFader fader;
    [Header("사망해도 남는 데이터")]
    [SerializeField] private PlayerProfile profile = new();

    public PlayerRun Player => player;
    public CameraFollower View => view;
    public ScreenFader Fader => fader;
    public PlayerProfile Profile => profile;
    public StageData Stage { get; private set; }
    public bool IsTraveling { get; private set; }

    private void Awake()
    {
        if (Instance != null)
        {
            gameObject.SetActive(false); // 자식이 켜지기 전에 막는다
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    /// <summary>씬이 열리면 StageEntry가 호출한다.</summary>
    public void BeginStage(StageData stage)
    {
        Stage = stage;
        if (stage.startsNewRun) BeginRun();
    }

    /// <summary>
    /// 장비를 해금하고 장착한다. 영구 성장이 새 무기에도 붙도록 런을 다시 시작하므로 허브에서만 쓴다.
    /// </summary>
    public void GrantLoadout(WeaponLoadout loadout)
    {
        profile.Equip(loadout);
        BeginRun();
    }

    public void Travel(StageData destination)
    {
        if (!IsTraveling) StartCoroutine(TravelRoutine(destination));
    }

    public void SnapCamera() => view.SetPositionImmediate();

    private void BeginRun() =>
        player.Begin(Stage.usesDefaultWeapons ? null : profile.Equipped, profile.PermanentUpgrades);

    private IEnumerator TravelRoutine(StageData destination)
    {
        IsTraveling = true;
        yield return fader.FadeOut();
        player.CancelAction();
        BulletPool.ReturnAll();
        yield return SceneManager.LoadSceneAsync(destination.SceneName);
        yield return null; // 새 씬의 Start가 끝난 뒤 화면을 연다
        GameManager.Instance.SetState(GameState.Playing);
        yield return fader.FadeIn();
        IsTraveling = false;
    }
}
