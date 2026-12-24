using UnityEngine;

// 하체는 진행 방향에 맞추고 상체는 캐릭터 정면을 유지한다.
public sealed class TorsoStabilizer
{
    private readonly Transform _root, _hips, _spine;
    private readonly Quaternion _restInverse;
    private Quaternion _written;

    // 애니메이션이 재생되기 전의 기본 자세에서 만든다.
    public TorsoStabilizer(Animator animator)
    {
        _root = animator.transform;
        foreach (Transform bone in animator.GetComponentsInChildren<Transform>(true))
        {
            if (bone.name == "Hips") _hips = bone;
            else if (bone.name == "Spine") _spine = bone;
        }
        if (_hips) _restInverse = Quaternion.Inverse(Quaternion.Inverse(_root.rotation) * _hips.rotation);
    }

    // torsoWeight: 상체 전용 모션을 정면에 맞추는 정도, legYaw: 하체만 더 돌릴 각도
    public void Apply(float torsoWeight, float legYaw)
    {
        // 애니메이터가 자세를 새로 쓰지 않은 프레임에는 겹쳐 돌리지 않는다.
        if (!_hips || !_spine || _spine.localRotation == _written) return;
        if (torsoWeight <= 0f && Mathf.Abs(legYaw) < 0.01f) return;
        Quaternion rootInverse = Quaternion.Inverse(_root.rotation);
        Quaternion spine = _spine.rotation;
        Quaternion turn = rootInverse * _hips.rotation * _restInverse;
        Quaternion fix = Quaternion.Slerp(Quaternion.identity, Quaternion.Inverse(turn), torsoWeight);
        _hips.rotation = Quaternion.AngleAxis(legYaw, _root.up) * _hips.rotation;
        _spine.rotation = _root.rotation * fix * rootInverse * spine;
        _written = _spine.localRotation;
    }
}
