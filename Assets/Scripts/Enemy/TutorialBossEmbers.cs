using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(TutorialBossAttack), typeof(EnemyController))]
public class TutorialBossEmbers : MonoBehaviour
{
    [System.Serializable]
    private struct Rift
    {
        public Transform bone;
        public Vector3 offset;
        public Vector3 rotation;
        [Tooltip("돌 안쪽 기운의 전체 폭, 높이, 깊이(m)")]
        public Vector3 size;
    }

    [System.Serializable]
    private struct Vent
    {
        public Transform bone;
        public Vector3 offset;
        [Min(0f)] public float width;
        [Min(0f)] public float height;
        public bool phaseTwoOnly;
    }

    [SerializeField] private Mesh cube;
    [SerializeField] private Material material;
    [SerializeField] private Rift[] body;
    [SerializeField] private Rift[] arch;
    [SerializeField] private Vent[] vents;

    [Header("분노")]
    [Tooltip("포효 시작 후 시간(초). 0은 평상시, 1은 분노 유지, 1을 넘으면 순간 분출")]
    [SerializeField] private AnimationCurve fury = new(
        new Keyframe(0f, 0f), new Keyframe(1.18f, 0f),
        new Keyframe(1.64f, 1.5f), new Keyframe(2.38f, 1f));
    [SerializeField, Min(1f)] private float bodyExpansion = 1.08f;
    [SerializeField, Min(1f)] private float archExpansion = 1.14f;

    [Header("틈에서 새는 기운")]
    [SerializeField, Min(0.001f)] private float followTime = 0.08f;
    [Tooltip("불길 길이에 비례해 끝이 뒤처지는 최대 거리")]
    [SerializeField, Range(0f, 0.9f)] private float maxBend = 0.55f;
    [SerializeField, Min(0.01f)] private float fadeDuration = 1.55f;
    [SerializeField, Min(0f)] private float smokeRise = 0.62f;

    private static readonly int FuryId = Shader.PropertyToID("_Fury");
    private static readonly int ArchId = Shader.PropertyToID("_Arch");
    private static readonly int PlumeId = Shader.PropertyToID("_Plume");
    private static readonly int FadeId = Shader.PropertyToID("_Fade");
    private TutorialBossAttack _attack;
    private EnemyController _enemy;
    private float _roarTime, _deathTime;
    private bool _dying, _firstFrame;
    private Matrix4x4[] _matrices;
    private Vector3[] _trailing;
    private RenderParams _bodyParams, _archParams, _ventParams;

    private void Awake()
    {
        _attack = GetComponent<TutorialBossAttack>();
        _enemy = GetComponent<EnemyController>();
        _matrices = new Matrix4x4[Mathf.Max(body.Length, Mathf.Max(arch.Length, vents.Length))];
        _trailing = new Vector3[vents.Length];
        _bodyParams = CreateParams();
        _archParams = CreateParams();
        _ventParams = CreateParams();
        _archParams.matProps.SetFloat(ArchId, 1f);
        _ventParams.matProps.SetFloat(PlumeId, 1f);
    }

    private RenderParams CreateParams() => new(material)
    {
        matProps = new MaterialPropertyBlock(),
        layer = gameObject.layer,
        shadowCastingMode = ShadowCastingMode.Off,
        receiveShadows = false,
        lightProbeUsage = LightProbeUsage.Off,
        reflectionProbeUsage = ReflectionProbeUsage.Off
    };

    private void OnEnable()
    {
        _dying = false;
        _firstFrame = true;
        _attack.OnMotion += HandleMotion;
        _enemy.OnDied += HandleDeath;
    }

    private void OnDisable()
    {
        _attack.OnMotion -= HandleMotion;
        _enemy.OnDied -= HandleDeath;
    }

    private void HandleMotion(TutorialBossAttack.Motion motion, float duration)
    {
        if (motion == TutorialBossAttack.Motion.Enrage) _roarTime = Time.time;
    }

    private void HandleDeath(EnemyController enemy)
    {
        _dying = true;
        _deathTime = Time.time;
    }

    private void LateUpdate()
    {
        float fade = _dying ? (Time.time - _deathTime) / fadeDuration : 0f;
        if (fade >= 1f) return;

        // 포효 도중 죽어도 그때의 밝기에서 바로 식는다.
        float elapsed = (_dying ? _deathTime : Time.time) - _roarTime;
        float power = _attack.Enhanced ? fury.Evaluate(elapsed) : 0f;
        DrawRifts(body, _bodyParams, bodyExpansion, power, fade);
        if (power > 0f) DrawRifts(arch, _archParams, archExpansion, power, fade);
        DrawVents(power, fade);
        _firstFrame = false;
    }

    private void DrawRifts(Rift[] rifts, RenderParams settings, float expansion, float power, float fade)
    {
        float scale = Mathf.LerpUnclamped(1f, expansion, power);
        int count = 0;
        foreach (var rift in rifts)
        {
            if (!rift.bone || rift.size.x <= 0f || rift.size.y <= 0f || rift.size.z <= 0f) continue;
            _matrices[count++] = rift.bone.localToWorldMatrix *
                Matrix4x4.TRS(rift.offset, Quaternion.Euler(rift.rotation), rift.size * scale);
        }
        Submit(settings, count, power, fade);
    }

    private void DrawVents(float power, float fade)
    {
        int count = 0;
        // 죽을 때 돌이 내려가도 남은 연기는 공중에서 흩어진다.
        float release = Mathf.SmoothStep(0f, 1f, fade * 2f);
        float follow = (1f - Mathf.Exp(-Time.deltaTime / followTime)) * (1f - release);
        for (int i = 0; i < vents.Length; i++)
        {
            var vent = vents[i];
            if (!vent.bone || vent.width <= 0f || vent.height <= 0f) continue;

            // 밑동은 틈에 붙이고 끝은 몸을 늦게 따라오며 위로 흐른다.
            Vector3 root = vent.bone.TransformPoint(vent.offset);
            if (_firstFrame) _trailing[i] = root;
            Vector3 lag = (_trailing[i] - root) * (1f - release);
            _trailing[i] = Vector3.Lerp(_trailing[i], root, follow);
            root = Vector3.Lerp(root, _trailing[i], release);
            float scale = vent.phaseTwoOnly ? Mathf.Min(1f, power) : 1f;
            if (scale <= 0f) continue;

            Vector3 lift = vent.height * scale * (Vector3.up + Vector3.ClampMagnitude(lag, maxBend));
            float width = vent.width * scale;
            // 셰이더의 밑동 높이(-0.66)에 돌 틈을 맞춘다.
            Vector3 center = root + lift * 0.33f + Vector3.up * (smokeRise * fade);
            _matrices[count++] = Matrix4x4.TRS(center, Quaternion.FromToRotation(Vector3.up, lift),
                new Vector3(width, lift.magnitude, width));
        }
        Submit(_ventParams, count, power, fade);
    }

    private void Submit(RenderParams settings, int count, float power, float fade)
    {
        if (count == 0) return;
        settings.matProps.SetFloat(FuryId, power);
        settings.matProps.SetFloat(FadeId, fade);
        Graphics.RenderMeshInstanced(settings, cube, 0, _matrices, count);
    }
}
