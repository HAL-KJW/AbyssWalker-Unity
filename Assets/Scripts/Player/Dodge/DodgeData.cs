using UnityEngine;

/// <summary>
/// 회피 방식별 수치 (대시 / 구르기)
/// </summary>
[CreateAssetMenu(fileName = "DodgeData", menuName = "Player/Dodge Data")]
public class DodgeData : ScriptableObject
{
    public DodgeType dodgeType;

    [Header("이동")]
    public float distance = 4f;
    public float duration = 0.3f;

    [Header("비용·제한")]
    public float staminaCost = 25f;
    public float cooldown = 0.3f;     // 회피 끝난 뒤 다음 회피까지 대기

    [Header("무적")]
    [Tooltip("회피 시작부터 무적 유지 시간(초)")]
    public float invincibleTime = 0.25f;

    public float Speed => duration > 0f ? distance / duration : 0f;
}
