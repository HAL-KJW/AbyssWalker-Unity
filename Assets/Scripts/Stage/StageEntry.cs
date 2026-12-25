using UnityEngine;

/// <summary>
/// 씬마다 하나씩 두는 시작점. 공용 묶음이 없으면 만들고 씬 규칙을 적용한다.
/// 어느 씬이든 바로 Play할 수 있다.
/// </summary>
[DefaultExecutionOrder(-1000)]
public sealed class StageEntry : MonoBehaviour
{
    [SerializeField] private StageData stage;
    [SerializeField] private GameCore corePrefab;
    [Tooltip("플레이어 시작 위치. 방을 생성하는 던전에서는 비운다.")]
    [SerializeField] private Transform playerSpawn;
    [Tooltip("이 씬에서 바로 Play할 때만 지급할 장비. 다른 씬에서 넘어오면 쓰지 않는다.")]
    [SerializeField] private WeaponLoadout directPlayLoadout;

    private void Awake()
    {
        if (GameCore.Instance != null) return;
        GameCore core = Instantiate(corePrefab);
        core.name = corePrefab.name;
        if (directPlayLoadout != null) core.Profile.Equip(directPlayLoadout);
    }

    private void Start()
    {
        GameCore core = GameCore.Instance;
        core.BeginStage(stage);
        if (playerSpawn == null) return;
        core.Player.MoveTo(playerSpawn);
        core.SnapCamera();
    }
}
