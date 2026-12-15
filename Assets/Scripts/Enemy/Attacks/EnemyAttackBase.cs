using UnityEngine;

/// <summary>
/// 적 공격 방식의 기반 (전략 패턴)
/// 상태 머신은 EnemyController, 공격 내용은 여기 하위 클래스
/// </summary>
public abstract class EnemyAttackBase : MonoBehaviour
{
    [SerializeField] protected EnemyTelegraph telegraph;
    [Tooltip("맞을 대상 레이어 (Player)")]
    [SerializeField] protected LayerMask targetMask;

    protected int Damage { get; private set; }

    // 예고 표시 크기
    protected abstract float TelegraphLength { get; }
    protected abstract float TelegraphWidth { get; }

    public void SetDamage(int damage) => Damage = damage;

    public virtual float Prepare(Transform target, float duration) => duration;

    public virtual void BeginWindup(float duration)
    {
        if (telegraph != null) telegraph.Show(TelegraphLength, TelegraphWidth, duration);
    }

    /// <summary>
    /// 예고 끝난 뒤 공격 시작
    /// </summary>
    public virtual void Execute(Transform target)
    {
        if (telegraph != null) telegraph.Hide();
    }

    /// <summary>
    /// 공격 진행 (돌진처럼 시간이 걸리는 공격용). 끝나면 true
    /// </summary>
    public virtual bool Tick(float deltaTime) => true;

    /// <summary>
    /// 공격 진행 예상 시간 (애니메이션 속도 맞춤용). 즉시 끝나는 공격은 0
    /// </summary>
    public virtual float ExpectedDuration => 0f;

    /// <summary>
    /// 사망·풀 반환 시 정리
    /// </summary>
    public virtual void Cancel()
    {
        if (telegraph != null) telegraph.Hide();
    }

    protected void Reset() => targetMask = LayerMask.GetMask("Player");
}
