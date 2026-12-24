using UnityEngine;

/// <summary>교체 발도 마지막 자세의 유지 시간과 납도 순서를 정한다.</summary>
[CreateAssetMenu(fileName = "KatanaSwapMotion", menuName = "Weapon/Swap Motion/Katana")]
public sealed class KatanaSwapMotion : ScriptableObject
{
    [SerializeField, Min(0f), InspectorName("마무리 유지 시간 (초)")]
    [Tooltip("대시 발도가 끝난 뒤 이 시간만큼 자세를 유지한다. 0이면 바로 납도한다.")]
    private float finishHoldSeconds = 0.4f;

    private const float MinSpeed = 0.01f;
    [SerializeField, Min(MinSpeed), InspectorName("납도 재생 속도 (배)")]
    [Tooltip("교체 후 칼을 넣는 동작에만 적용한다. 1은 원래 속도, 2는 두 배 빠르게 재생한다.")]
    private float sheatheSpeed = 1f;

    [SerializeField, InspectorName("대시 발도")] private AnimationClip dashSlash;
    [SerializeField, InspectorName("납도")] private AnimationClip sheathe;

    [SerializeField, InspectorName("기준 전진 거리 (m)")]
    [Tooltip("교체 대시와 미리보기에 공통으로 쓰는 이동 곡선")]
    private AnimationCurve previewTravel;

    public float PreviewDistance(float elapsed) =>
        DashEnd > 0f && previewTravel != null ? previewTravel.Evaluate(Mathf.Clamp01(elapsed / DashEnd)) : 0f;

    public float TravelProgress(float elapsed)
    {
        float end = PreviewDistance(DashEnd);
        return end > 0f ? Mathf.Clamp01(PreviewDistance(elapsed) / end) : 0f;
    }

    public bool IsReady => dashSlash && sheathe && dashSlash.length > 0f && sheathe.length > 0f;
    public float FinishHoldSeconds => Mathf.Max(0f, finishHoldSeconds);
    public float DashEnd => dashSlash ? dashSlash.length : 0f;
    public float SheatheStart => DashEnd + FinishHoldSeconds;
    private float SheatheSpeed => Mathf.Max(MinSpeed, sheatheSpeed);
    public float SheatheDuration => sheathe ? sheathe.length / SheatheSpeed : 0f;
    public float Duration => SheatheStart + SheatheDuration;

    // 음수이면 아직 발도 중이거나 마무리 자세를 유지하고 있다.
    public float SheatheTime(float elapsed) => (elapsed - SheatheStart) * SheatheSpeed;

    // 교체 시작부터 흐른 시간으로 클립과 재생 위치를 함께 구한다.
    public AnimationClip GetSample(float elapsed, out float clipSeconds)
    {
        if (!IsReady)
        {
            clipSeconds = 0f;
            return null;
        }

        if (elapsed < SheatheStart)
        {
            clipSeconds = Mathf.Clamp(elapsed, 0f, DashEnd);
            return dashSlash;
        }

        clipSeconds = Mathf.Clamp(SheatheTime(elapsed), 0f, sheathe.length);
        return sheathe;
    }
}
