using UnityEngine;

/// <summary>
/// 씬 하나의 규칙 (튜토리얼, 허브, 던전마다 하나)
/// </summary>
[CreateAssetMenu(menuName = "AbyssWalker/Stage", fileName = "Stage_")]
public class StageData : ScriptableObject
{
    public string displayName;
#if UNITY_EDITOR
    [Tooltip("불러올 씬. Build Settings에도 등록해야 한다.")]
    [SerializeField] private UnityEditor.SceneAsset scene;
#endif
    [SerializeField, HideInInspector] private string sceneName;

    [Header("입장")]
    [Tooltip("켜면 체력·강화 같은 런 데이터를 처음으로 되돌린다. 해금·장비·영구 성장은 유지한다.")]
    public bool startsNewRun = true;
    [Tooltip("켜면 지급받은 장비 대신 기본 권총·단검을 쓴다.")]
    public bool usesDefaultWeapons;

    [Header("사망")]
    [Tooltip("사망 화면의 버튼을 누르면 이동할 곳")]
    public StageData deathDestination;
    public string deathButtonText = "다시 시작";

    public string SceneName => sceneName;

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (scene != null) sceneName = scene.name;
    }
#endif
}
