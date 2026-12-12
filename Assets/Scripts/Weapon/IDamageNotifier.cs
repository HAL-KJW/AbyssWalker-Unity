using System;

/// <summary>
/// 피격 알림 (피격 이펙트 등에서 구독)
/// </summary>
public interface IDamageNotifier
{
    event Action OnDamaged;
}
