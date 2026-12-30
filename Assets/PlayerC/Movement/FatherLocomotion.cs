using UnityEngine;

// 라이플 조준 자세를 유지하고 기존 조깅과 대시에서 하체와 옷자락을 빌린다.
public sealed class FatherLocomotion : MonoBehaviour
{
    [SerializeField] private AnimationClip clip;
    [SerializeField] private SkinnedMeshRenderer skin;
    [SerializeField] private Transform spine, grip;
    [SerializeField] private Vector3 barrel = Vector3.down;
    [SerializeField, Min(0)] private int idleFrame;
    [SerializeField] private Vector2Int jog = new(162, 200), dash = new(347, 394);
    [SerializeField, Min(0.01f)] private float stride = 3.17f;
    [SerializeField, Min(0.01f)] private float blendSeconds = 0.1f;
    [SerializeField, Range(0.01f, 0.5f)] private float dashBlend = 0.16f;
    [SerializeField, Min(1)] private float turnRate = 900f;
    [SerializeField, Range(0, 90)] private float twistLimit = 70f;

    [SerializeField, Range(0, 45)] private float reverseMargin = 8f;
    private Transform[] lower;
    private Pose[] idlePose, jogPoses, dashPoses;
    private Quaternion spineRest;
    private float cycle, weight, heading, aimOffset;
    private bool reverse;

    private void Awake()
    {
        lower = System.Array.FindAll(skin.bones, bone => !bone.IsChildOf(spine));
        // 캐릭터 전체를 매번 재생하지 않고 필요한 하체와 코트만 읽어 둔다.
        jogPoses = ReadFrames(jog.x, jog.y);
        dashPoses = ReadFrames(dash.x, dash.y);
        idlePose = ReadFrames(idleFrame, idleFrame);
        spineRest = Quaternion.Inverse(transform.rotation) * spine.rotation;
        Vector3 forward = transform.InverseTransformDirection(grip.TransformDirection(barrel));
        aimOffset = Vector3.SignedAngle(Vector3.forward, Vector3.ProjectOnPlane(forward, Vector3.up), Vector3.up);
    }

    private Pose[] ReadFrames(int first, int last)
    {
        var poses = new Pose[(last - first + 1) * lower.Length];
        int index = 0;
        for (int frame = first; frame <= last; frame++)
        {
            clip.SampleAnimation(gameObject, frame / clip.frameRate);
            foreach (var bone in lower)
            {
                bone.GetLocalPositionAndRotation(out var position, out var rotation);
                poses[index++] = new Pose(position, rotation);
            }
        }
        return poses;
    }

    public void ResetPose(Vector3 aim)
    {
        cycle = weight = 0;
        reverse = false;
        heading = Yaw(aim) - aimOffset;
        Tick(aim, Vector3.zero, -1, 0, 0);
    }

    private static float Yaw(Vector3 v) => Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg;

    public void Tick(Vector3 aim, Vector3 move, float dodge, float meters, float dt)
    {
        bool moving = move != Vector3.zero;
        float target = Yaw(aim) - aimOffset;
        // 직각 근처에서 작은 조준 변화로 발 순서가 뒤집히지 않게 한다.
        float alignment = Vector3.Dot(aim, move);
        float margin = Mathf.Sin(reverseMargin * Mathf.Deg2Rad);
        if (!moving || alignment > margin) reverse = false;
        else if (alignment < -margin) reverse = true;
        float legs = moving ? Yaw(reverse ? -move : move) : target;
        heading = Mathf.MoveTowardsAngle(heading, legs, turnRate * dt);
        heading = target + Mathf.Clamp(Mathf.DeltaAngle(target, heading), -twistLimit, twistLimit);
        transform.rotation = Quaternion.Euler(0, heading, 0);
        weight = Mathf.MoveTowards(weight, moving && dodge < 0 ? 1 : 0, dt / blendSeconds);
        if (dodge < 0) cycle = Mathf.Repeat(cycle + (reverse ? -meters : meters) / stride, 1f);
        float amount = dodge < 0 ? 0 : Mathf.SmoothStep(0, 1, Mathf.Min(dodge, 1 - dodge) / dashBlend);
        for (int i = 0; i < lower.Length; i++)
        {
            Pose value = idlePose[i];
            if (weight > 0) value = Blend(value, At(jogPoses, i, cycle), weight);
            if (amount > 0) value = Blend(value, At(dashPoses, i, dodge), amount);
            lower[i].SetLocalPositionAndRotation(value.position, value.rotation);
        }
        spine.rotation = Quaternion.Euler(0, target, 0) * spineRest;
    }

    private Pose At(Pose[] frames, int joint, float phase)
    {
        int last = frames.Length / lower.Length - 1;
        float frame = phase * last;
        int first = Mathf.FloorToInt(frame);
        int next = Mathf.Min(first + 1, last);
        return Blend(frames[first * lower.Length + joint], frames[next * lower.Length + joint], frame - first);
    }

    private static Pose Blend(Pose a, Pose b, float t) => new(
        Vector3.Lerp(a.position, b.position, t), Quaternion.Slerp(a.rotation, b.rotation, t));
}
