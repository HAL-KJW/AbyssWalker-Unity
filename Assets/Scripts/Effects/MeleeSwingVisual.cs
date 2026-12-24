using UnityEngine;

/// <summary>
/// 근접 공격 시 공격 범위(부채꼴)를 잠깐 보여주는 이펙트
/// MeleeWeapon은 판정만, 표시는 여기서 담당
/// </summary>
[RequireComponent(typeof(MeleeWeapon))]
public class MeleeSwingVisual : MonoBehaviour
{
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    [Tooltip("씬의 SwingArc 자식 (높이·머티리얼은 그 오브젝트에서 조절)")]
    [SerializeField] private MeshRenderer arcRenderer;
    [SerializeField] private Color color = new Color(1f, 0.85f, 0.4f, 0.6f);
    [Tooltip("표시 후 사라지는 시간(초)")]
    [SerializeField] private float duration = 0.15f;
    [Tooltip("부채꼴 분할 수 (클수록 매끄러움)")]
    [SerializeField, Range(4, 64)] private int segments = 16;

    private MeleeWeapon _weapon;
    private MeshRenderer _renderer;
    private Mesh _mesh;
    private MaterialPropertyBlock _block;
    private float _builtRange = -1f, _builtAngle = -1f;
    private float _endTime;

    private void Awake()
    {
        _weapon = GetComponent<MeleeWeapon>();
        _weapon.OnSwing += Show;
        _block = new MaterialPropertyBlock();
        SetupArc();
        enabled = false;
    }

    private void OnDestroy()
    {
        _weapon.OnSwing -= Show;
        if (_mesh != null) Destroy(_mesh);
    }

    private void Show(float range, float angle)
    {
        if (_weapon.Sequence != null) return;
        if (!Mathf.Approximately(range, _builtRange) || !Mathf.Approximately(angle, _builtAngle))
            BuildMesh(range, angle); // 범위가 바뀔 때만 메시 재생성

        _endTime = Time.time + duration;
        _renderer.enabled = true;
        enabled = true;
    }

    private void Update()
    {
        float t = (_endTime - Time.time) / duration; // 1 → 0 으로 페이드
        if (t <= 0f) { enabled = false; return; }

        Color c = color;
        c.a *= t;
        _block.SetColor(BaseColorId, c);
        _renderer.SetPropertyBlock(_block);
    }

    private void OnDisable()
    {
        if (_renderer != null) _renderer.enabled = false;
    }

    private void SetupArc()
    {
        _renderer = arcRenderer;
        _renderer.enabled = false;
        _mesh = new Mesh { name = "SwingArc" };
        _renderer.GetComponent<MeshFilter>().sharedMesh = _mesh; // 메시는 런타임에 범위에 맞춰 생성
    }

    // 로컬 +Z 방향 기준 부채꼴 메시
    private void BuildMesh(float range, float angle)
    {
        _builtRange = range;
        _builtAngle = angle;

        var vertices = new Vector3[segments + 2];
        var triangles = new int[segments * 3];
        vertices[0] = Vector3.zero;
        float start = -angle * 0.5f;
        float step = angle / segments;

        for (int i = 0; i <= segments; i++)
        {
            float rad = (start + step * i) * Mathf.Deg2Rad;
            vertices[i + 1] = new Vector3(Mathf.Sin(rad), 0f, Mathf.Cos(rad)) * range;
        }
        for (int i = 0; i < segments; i++)
        {
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = i + 1;
            triangles[i * 3 + 2] = i + 2;
        }

        _mesh.Clear();
        _mesh.vertices = vertices;
        _mesh.triangles = triangles;
        _mesh.RecalculateBounds();
    }
}
