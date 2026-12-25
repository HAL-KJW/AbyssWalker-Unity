using System;
using UnityEngine;

/// <summary>
/// 플레이어 스태미나
/// 근접 공격·달리기·회피에 소모, 쓰지 않으면 잠시 후 자동 회복
/// </summary>
[RequireComponent(typeof(PlayerStats))]
public class PlayerStamina : MonoBehaviour
{
    [SerializeField] private float regenDelay = 0.8f; // 마지막 소모 후 회복 시작까지 대기(초)

    private PlayerRuntimeData _stats;
    private float _regenResumeTime;

    public float Current { get; private set; }
    public float Max => _stats.MaxStamina;
    public bool IsUnlimited { get; set; } // 개발자 메뉴용. 켜면 소모하지 않는다

    public event Action<float, float> OnStaminaChanged; // (현재, 최대) - UI용

    private void Start() => ResetRun();

    public void ResetRun()
    {
        // PlayerStats.Awake 이후에 참조해야 한다
        _stats ??= GetComponent<PlayerStats>().RuntimeData;
        _regenResumeTime = 0f;
        Current = Max;
        Notify();
    }

    private void Update()
    {
        if (Current >= Max || Time.time < _regenResumeTime) return;

        Current = Mathf.Min(Max, Current + _stats.StaminaRegen * Time.deltaTime);
        Notify();
    }

    public bool TryConsume(float amount)
    {
        if (IsUnlimited) return true;
        if (Current < amount) return false;

        Current -= amount;
        _regenResumeTime = Time.time + regenDelay;
        Notify();
        return true;
    }

    /// <summary>
    /// 지속 소모 (달리기 등). 남은 만큼만 깎고, 바닥나면 false
    /// </summary>
    public bool Drain(float amount)
    {
        if (IsUnlimited) return true;
        if (Current <= 0f) return false;
        Current = Mathf.Max(0f, Current - amount);
        _regenResumeTime = Time.time + regenDelay;
        Notify();
        return Current > 0f;
    }

    private void Notify() => OnStaminaChanged?.Invoke(Current, Max);
}
