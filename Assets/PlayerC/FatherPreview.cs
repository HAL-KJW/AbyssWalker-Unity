using System;
using UnityEngine;

// 검증 씬에서만 기존 자세를 순서대로 재생한다.
[RequireComponent(typeof(Animator))]
public sealed class FatherPreview : MonoBehaviour
{
    [SerializeField] private AnimationClip motion;
    [SerializeField] private GameObject rifle, katana, sheath;
    [SerializeField, Min(1)] private int rifleFrames;
    [SerializeField] private bool autoPlay = true;
    private double elapsed;
    private bool? ranged;

    private void Update()
    {
        if (!autoPlay) return;
        Sample(elapsed);
        elapsed += Time.deltaTime;
    }

    public void Sample(double seconds)
    {
        int count = Mathf.RoundToInt(motion.length * motion.frameRate) + 1;
        // 시간 누적 오차만 흡수하고 서로 다른 동작 사이는 보간하지 않는다.
        const double frameTolerance = 0.001;
        int frame = (int)(Math.Floor(seconds * motion.frameRate + frameTolerance) % count);
        if (frame < 0) frame += count;
        motion.SampleAnimation(gameObject, Mathf.Min(frame / motion.frameRate, motion.length));

        bool next = frame < rifleFrames;
        if (next == ranged) return;
        ranged = next;
        rifle.SetActive(next);
        katana.SetActive(!next);
        sheath.SetActive(!next);
    }
}
