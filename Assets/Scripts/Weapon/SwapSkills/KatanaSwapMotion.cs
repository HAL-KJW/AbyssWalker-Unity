using UnityEngine;

/// <summary>교체 발도 마지막 자세의 유지 시간과 납도 순서를 정한다.</summary>
[CreateAssetMenu(fileName = "KatanaSwapMotion", menuName = "Weapon/Swap Motion/Katana")]
public sealed class KatanaSwapMotion : ScriptableObject
{
    [SerializeField, Min(0f), InspectorName("마무리 유지 시간 (초)")]
    [Tooltip("대시 발도가 끝난 뒤 이 시간만큼 자세를 유지한다. 0이면 바로 납도한다.")]
    private float finishHoldSeconds = 0.4f;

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
    public float Duration => SheatheStart + (sheathe ? sheathe.length : 0f);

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

        clipSeconds = Mathf.Clamp(elapsed - SheatheStart, 0f, sheathe.length);
        return sheathe;
    }
}
