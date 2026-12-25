#if UNITY_EDITOR || DEBUG
using UnityEngine;
using UnityEngine.AI;

/// <summary>적 전부 처치, AI 정지, 적 소환</summary>
public sealed class DevCombatSection : DevSection
{
    protected override void Build()
    {
        Add("적 전부 처치 · 방 클리어", () => DungeonManager.Instance.CurrentRoom.KillAll(), null, CanFight);
        Add("적 AI 정지", () => EnemyController.IsAIPaused = !EnemyController.IsAIPaused,
            () => EnemyController.IsAIPaused);
        foreach (EnemyController enemy in Data.enemies)
            Add($"소환: {enemy.Data.enemyName}", () => Spawn(enemy), null, CanFight);
    }

    private void OnDestroy() => EnemyController.IsAIPaused = false;

    private static bool CanFight() =>
        IsPlayable && DungeonManager.Instance != null && DungeonManager.Instance.CanJump;

    // 방 클리어에 필요한 적 수에는 넣지 않는다.
    private void Spawn(EnemyController prefab)
    {
        Transform player = Core.Player.transform;
        Vector3 position = player.position + player.forward * Data.spawnDistance;
        if (NavMesh.SamplePosition(position, out NavMeshHit hit, Data.spawnSearchRadius, NavMesh.AllAreas))
            EnemyPool.Instance.Spawn(prefab, hit.position);
        else
            Debug.LogWarning("[DevMenu] 플레이어 앞에 적을 소환할 바닥이 없습니다.");
    }
}
#endif
