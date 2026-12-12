using System;
using UnityEngine;

/// <summary>
/// 전투방 구성 (웨이브별 적 종류·수)
/// </summary>
[CreateAssetMenu(fileName = "RoomData", menuName = "Room/Room Data")]
public class RoomData : ScriptableObject
{
    [Serializable]
    public class SpawnGroup
    {
        public EnemyController prefab;
        [Min(1)] public int count = 1;
    }

    [Serializable]
    public class Wave
    {
        public SpawnGroup[] groups;
        [Tooltip("남은 적이 이 수 이하가 되면 다음 웨이브 시작 (0 = 전멸 후)")]
        [Min(0)] public int nextWaveWhenRemaining = 0;
    }

    public Wave[] waves;

    [Tooltip("소환 예고 표시 후 적이 나오기까지 시간(초)")]
    public float spawnWarningTime = 0.8f;
    [Tooltip("같은 웨이브 안에서 적끼리 나오는 간격(초)")]
    public float spawnStagger = 0.15f;
}
