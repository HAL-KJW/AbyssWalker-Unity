using UnityEngine;

/// <summary>
/// 근접 공격 시 공격 범위(부채꼴)를 잠깐 보여주는 이펙트
/// MeleeWeapon은 판정만, 표시는 여기서 담당
/// </summary>
[RequireComponent(typeof(MeleeWeapon))]
public class MeleeSwingVisual : MonoBehaviour
{
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private const int Segments = 16; // 부채꼴 분할 수

    [SerializeField] private Material material;
    [SerializeField] private Color color = new Color(1f, 0.85f, 0.4f, 0.6f);
    [SerializeField] private float duration = 0.15f;
    [SerializeField] private float heightOffset = -0.9f; // 플레이어 중심 기준 바닥 높이

    private MeleeWeapon _weapon;
    private MeshFilter _filter;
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
        CreateArcObject();
        enabled = false;
    }

    private void OnDestroy()
    {
        _weapon.OnSwing -= Show;
        if (_mesh != null) Destroy(_mesh);
    }

    private void Show(float range, float angle)
    {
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

    private void CreateArcObject()
    {
        var go = new GameObject("SwingArc");
        go.transform.SetParent(transform, false);
        go.transform.localPosition = new Vector3(0f, heightOffset, 0f);
        _filter = go.AddComponent<MeshFilter>();
        _renderer = go.AddComponent<MeshRenderer>();
        _renderer.sharedMaterial = material;
        _renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        _renderer.receiveShadows = false;
        _renderer.enabled = false;
        _mesh = new Mesh { name = "SwingArc" };
        _filter.sharedMesh = _mesh;
    }

    // 로컬 +Z 방향 기준 부채꼴 메시
    private void BuildMesh(float range, float angle)
    {
        _builtRange = range;
        _builtAngle = angle;

        var vertices = new Vector3[Segments + 2];
        var triangles = new int[Segments * 3];
        vertices[0] = Vector3.zero;
        float start = -angle * 0.5f;
        float step = angle / Segments;

        for (int i = 0; i <= Segments; i++)
        {
            float rad = (start + step * i) * Mathf.Deg2Rad;
            vertices[i + 1] = new Vector3(Mathf.Sin(rad), 0f, Mathf.Cos(rad)) * range;
        }
        for (int i = 0; i < Segments; i++)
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
