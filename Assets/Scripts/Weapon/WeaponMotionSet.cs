using System.Collections.Generic;
using UnityEngine;

/// <summary>무기별로 쓸 모션 버전을 고른다. 플레이 중에 바꿔도 바로 적용된다.</summary>
[CreateAssetMenu(fileName = "WeaponMotions", menuName = "Weapon/Motion Set")]
public sealed class WeaponMotionSet : ScriptableObject
{
    public enum Version
    {
        [InspectorName("Codex (기존)")] Codex,
        [InspectorName("Claude (개선)")] Claude
    }

    [Header("모션 버전 선택")]
    [SerializeField, InspectorName("권총")] private Version pistol = Version.Claude;
    [SerializeField, InspectorName("단검")] private Version dagger = Version.Claude;
    [SerializeField, InspectorName("라이플")] private Version rifle = Version.Claude;
    [SerializeField, InspectorName("카타나")] private Version katana = Version.Claude;

    [Header("Claude 클립 연결")]
    [SerializeField, InspectorName("라이플 교체표")] private AnimatorOverrideController rifleClaude;
    [SerializeField, InspectorName("카타나 교체표")] private AnimatorOverrideController katanaClaude;

    public Version Pistol => pistol;
    public Version Dagger => dagger;
    public Version Rifle => rifle;
    public Version Katana => katana;

    // 교체표에 없거나 Codex를 고른 클립은 비워서 원래 클립을 쓴다.
    public void Fill(List<KeyValuePair<AnimationClip, AnimationClip>> clips)
    {
        for (int i = 0; i < clips.Count; i++)
        {
            AnimationClip source = clips[i].Key;
            AnimationClip clip = Find(rifle, rifleClaude, source);
            if (!clip) clip = Find(katana, katanaClaude, source);
            clips[i] = new KeyValuePair<AnimationClip, AnimationClip>(source, clip);
        }
    }

    private static AnimationClip Find(Version version, AnimatorOverrideController table, AnimationClip source)
    {
        if (version == Version.Codex || !table) return null;
        AnimationClip clip = table[source];
        return clip == source ? null : clip;
    }
}
