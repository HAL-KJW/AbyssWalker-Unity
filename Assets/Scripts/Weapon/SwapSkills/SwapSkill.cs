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
    [SerializeField] private LayerMask blinkBlockMask; // 순간이동을 막는 레이어 (벽, 적)

    private const float BlinkRadius = 0.3f;
    private const float BlinkSkin = 0.1f;   // 벽에 박히지 않도록 남기는 거리
    private const float BlinkHeight = 0.5f; // 바닥에 걸리지 않도록 띄우는 높이

    public abstract void Execute(in SwapSkillContext context);

    /// <summary>
    /// 지정 방향으로 짧게 순간이동 (장애물 앞에서 멈춤)
    /// </summary>
    protected void Blink(Transform owner, Vector3 direction, float distance)
    {
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f) return;
        direction.Normalize();

        Vector3 origin = owner.position + Vector3.up * BlinkHeight;
        if (Physics.SphereCast(origin, BlinkRadius, direction, out RaycastHit hit, distance, blinkBlockMask, QueryTriggerInteraction.Ignore))
        {
            distance = Mathf.Max(0f, hit.distance - BlinkSkin);
        }

        owner.position += direction * distance;
    }
}
