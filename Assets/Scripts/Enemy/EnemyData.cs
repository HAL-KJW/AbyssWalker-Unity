using UnityEngine;

/// <summary>
/// 적 공통 스탯 (공격 방식별 수치는 프리팹의 공격 컴포넌트에)
/// </summary>
[CreateAssetMenu(fileName = "EnemyData", menuName = "Enemy/EnemyData")]
public class EnemyData : ScriptableObject
{
    [Header("기본 정보")]
    public string enemyName;
    public bool isBoss;

    [Header("스탯")]
    public int maxHealth = 3;
    public float moveSpeed = 3f;
    public int attackDamage = 1;

    [Header("AI")]
    [Tooltip("이 거리 안에 플레이어가 들어오면 추적 시작")]
    public float detectRange = 30f;
    [Tooltip("이 거리 안이면 공격 시작")]
    public float attackRange = 1.5f;
    [Tooltip("이보다 가까우면 뒤로 물러남 (0이면 안 물러남, 원거리용)")]
    public float keepDistance = 0f;
    [Tooltip("경로 갱신 간격(초)")]
    public float aiUpdateInterval = 0.2f;

    [Header("공격 타이밍")]
    [Tooltip("공격 예고 시간(초)")]
    public float windupTime = 0.6f;
    [Tooltip("공격 후 쉬는 시간(초)")]
    public float recoverTime = 0.8f;
}
