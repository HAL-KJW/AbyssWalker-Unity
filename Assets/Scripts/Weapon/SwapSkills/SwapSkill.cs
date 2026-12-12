using UnityEngine;

/// <summary>
/// 교체 스킬에 넘기는 정보
/// </summary>
public readonly struct SwapSkillContext
{
    public readonly Weapon Weapon;  // 새로 꺼낸 무기
    public readonly Transform Owner;

    public SwapSkillContext(Weapon weapon, Transform owner)
    {
        Weapon = weapon;
        Owner = owner;
    }
}

/// <summary>
/// 무기 교체 시 발동하는 스킬 (ScriptableObject)
/// 새 스킬은 이 클래스를 상속해 Execute만 구현하면 된다
/// </summary>
public abstract class SwapSkill : ScriptableObject
{
    [Header("순간이동 판정")]
    [Tooltip("순간이동을 막는 레이어 (벽, 장애물, 적)")]
    [SerializeField] private LayerMask blinkBlockMask;
    [Tooltip("판정 캡슐 반경 (플레이어 캡슐 반경과 같게)")]
    [SerializeField] private float blinkRadius = 0.5f;
    [Tooltip("판정 캡슐 아래·위 끝 높이 (플레이어 중심 기준). 낮은 상자·벽도 걸리게")]
    [SerializeField] private float blinkBottom = -0.6f;
    [SerializeField] private float blinkTop = 0.6f;
    [Tooltip("벽에 박히지 않도록 남기는 거리")]
    [SerializeField] private float blinkSkin = 0.1f;

    public abstract void Execute(in SwapSkillContext context);

    /// <summary>
    /// 지정 방향으로 짧게 순간이동 (장애물 앞에서 멈춤)
    /// </summary>
    protected void Blink(Transform owner, Vector3 direction, float distance)
    {
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f) return;
        direction.Normalize();

        // 플레이어 몸 높이만큼 캡슐로 검사 (낮은 장애물도 통과 못 함)
        Vector3 bottom = owner.position + Vector3.up * blinkBottom;
        Vector3 top = owner.position + Vector3.up * blinkTop;
        if (Physics.CapsuleCast(bottom, top, blinkRadius, direction, out RaycastHit hit, distance, blinkBlockMask, QueryTriggerInteraction.Ignore))
        {
            distance = Mathf.Max(0f, hit.distance - blinkSkin);
        }

        owner.position += direction * distance;
    }
}
