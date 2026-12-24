using System.Collections.Generic;
using UnityEngine;

// 매 프레임 실제 검의 양 끝을 기록한다. 한 메시로 잔상과 타격 불꽃을 그린다.
[DefaultExecutionOrder(180)]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public sealed class BladeTrail : MonoBehaviour
{
    [Header("칼날")]
    [SerializeField, Range(0, 1)] private float inner = 0.27f;
    [SerializeField, Min(1f)] private float outer = 1.12f;
    [SerializeField, Range(1, 8)] private int subdivisions = 3;
    [SerializeField, Range(8, 128)] private int samples = 40;

    [Header("접촉과 총구 섬광")]
    [SerializeField, Range(1, 16)] private int burstCount = 8;
    [SerializeField, Range(2, 16)] private int sparks = 7;
    [SerializeField, Min(0.01f)] private float impactDuration = 0.15f, flashDuration = 0.055f;
    [SerializeField, Min(0f)] private float impactSize = 0.56f, flashSize = 0.32f;
    [SerializeField, Min(0f)] private float shardScale = 0.86f;
    [SerializeField] private Color flashTint = new(1f, 0.55f, 0.14f);

    [Header("순보 몸 잔상")]
    [SerializeField, Range(1, 6), InspectorName("잔상 수")] private int echoCount = 4;
    [Tooltip("순보가 끝난 뒤 첫 잔상이 흐려지기 전까지의 시간")]
    [SerializeField, Min(0f), InspectorName("잔상 유지 시간 (초)")] private float echoHold = 0.14f;
    [Tooltip("0이면 몸 잔상만 끈다. 검기와 타격은 그대로 유지한다.")]
    [SerializeField, Range(0f, 1f), InspectorName("잔상 농도")] private float echoOpacity = 0.74f;
    [Tooltip("출발점부터 다음 잔상이 흐려지기 시작할 때까지의 간격")]
    [SerializeField, Min(0f), InspectorName("소멸 간격 (초)")] private float echoInterval = 0.07f;
    [SerializeField, Min(0.01f), InspectorName("각 잔상이 흐려지는 시간 (초)")] private float echoFade = 0.14f;
    private KatanaEcho _echo;

    internal void BindEcho(SkinnedMeshRenderer skin) =>
        _echo = new KatanaEcho(skin, _renderer.sharedMaterial, echoCount);

    internal void StartEcho(Color color, float duration, float distance) =>
        _echo.Begin(color, duration, distance, echoHold, echoOpacity, echoInterval, echoFade);

    private struct Edge
    {
        public Vector3 root, tip, side;
        public float time, life, width;
        public Color color;
        public int cut;
    }

    private struct Burst
    {
        public Vector3 point, axis;
        public float time, life, size;
        public Color color;
    }

    private Transform _grip, _tip, _camera;
    private MeshRenderer _renderer;
    private Mesh _mesh;
    private Edge[] _edges;
    private Burst[] _bursts;
    private int _used, _slot;
    private bool _active;
    private List<Vector3> _vertices;
    private List<Color> _colors;
    private List<Vector2> _uv;
    private List<int> _indices;

    public void Bind(Transform grip, Transform tip)
    {
        _grip = grip;
        _tip = tip;
        _camera = Camera.main.transform;
        _renderer = GetComponent<MeshRenderer>();
        _mesh = new Mesh { name = "BladeTrail" };
        _mesh.MarkDynamic();
        GetComponent<MeshFilter>().sharedMesh = _mesh;
        _edges = new Edge[samples];
        _bursts = new Burst[burstCount];
        int capacity = samples * (subdivisions + 1) * 4 + burstCount * sparks * 4;
        _vertices = new(capacity);
        _colors = new(capacity);
        _uv = new(capacity);
        _indices = new(capacity * 3);
        Clear();
    }

    private void OnDestroy()
    {
        _echo?.Dispose();
        if (_mesh) Destroy(_mesh);
    }

    public void Clear()
    {
        _echo?.Clear();
        _used = 0;
        System.Array.Clear(_bursts, 0, _bursts.Length);
        _renderer.enabled = false;
        _active = false;
    }

    public void Sample(int cut, Color tint, float life, float width)
    {
        if (_used == _edges.Length)
        {
            System.Array.Copy(_edges, 1, _edges, 0, --_used);
        }
        Vector3 side = Vector3.zero;
        if (_used > 0 && _edges[_used - 1].cut == cut)
        {
            ref Edge last = ref _edges[_used - 1];
            side = Vector3.Cross(_camera.forward, _tip.position - last.tip).normalized;
            last.side = (last.side + side).normalized;
        }
        _edges[_used++] = new Edge
        {
            root = _grip.position, tip = _tip.position, time = Time.time, life = life,
            cut = cut, color = tint, width = width, side = side
        };
        _active = true;
    }

    public void Impact(Vector3 point, Color tint, float scale)
    {
        AddBurst(point, Vector3.zero, tint, impactDuration, impactSize * scale);
        if (scale <= 1f || _used < 2 || shardScale <= 0f) return;
        Vector3 sweep = _edges[_used - 1].tip - _edges[_used - 2].tip;
        AddBurst(point, sweep.normalized, tint, impactDuration * scale, impactSize * scale * shardScale);
    }
    public void Flash(Vector3 point, Vector3 direction) => AddBurst(point, direction, flashTint, flashDuration, flashSize);

    private void AddBurst(Vector3 point, Vector3 axis, Color tint, float duration, float size)
    {
        _bursts[_slot] = new Burst { point = point, axis = axis, color = tint, time = Time.time, life = duration, size = size };
        _slot = (_slot + 1) % _bursts.Length;
        _active = true;
    }

    private void LateUpdate()
    {
        _echo?.Draw();
        if (!_active) return;
        float now = Time.time;
        _vertices.Clear();
        _colors.Clear();
        _uv.Clear();
        _indices.Clear();
        int kept = 0;
        for (int i = 0; i < _used; i++)
        {
            Edge current = _edges[i];
            if (now - current.time > current.life) continue;
            if (kept > 0 && _edges[kept - 1].cut == current.cut)
                Segment(_edges[kept - 1], current, now);
            _edges[kept++] = current;
        }
        _used = kept;
        bool active = kept > 0;
        foreach (Burst burst in _bursts)
        {
            float age = now - burst.time;
            if (age >= burst.life) continue;
            DrawBurst(burst, age / burst.life);
            active = true;
        }

        _renderer.enabled = _indices.Count > 0;
        _active = active;
        if (!_renderer.enabled) return;
        _mesh.Clear(false);
        _mesh.SetVertices(_vertices);
        _mesh.SetColors(_colors);
        _mesh.SetUVs(0, _uv);
        _mesh.SetTriangles(_indices, 0);
    }

    private void Segment(Edge a, Edge b, float now)
    {
        // 손은 선형으로, 날 방향은 구면으로 보간해 빠른 베기에서도 길이를 유지한다.
        for (int j = 0; j <= subdivisions; j++)
        {
            float t = (float)j / subdivisions;
            Vector3 hilt = Vector3.Lerp(a.root, b.root, t);
            Vector3 blade = Vector3.Slerp(a.tip - a.root, b.tip - b.root, t);
            float age = (now - Mathf.Lerp(a.time, b.time, t)) / b.life;
            Add(hilt + blade * Mathf.Lerp(inner, 1f, age * age), b.color, age, 0f);
            Add(hilt + blade * outer, b.color, age, 1f);
            if (j > 0) Quad(2);
            // 칼날이 옆으로 서도 끝의 가는 빛이 보이게 한다.
            Vector3 edge = hilt + blade;
            Vector3 width = Vector3.Lerp(a.side, b.side, t) * (b.width * (1f - age));
            Add(edge - width, b.color, age, 4f);
            Add(edge + width, b.color, age, 5f);
            if (j > 0) Quad(2);
        }
    }

    private void DrawBurst(Burst burst, float age)
    {
        bool shot = burst.axis != Vector3.zero;
        Color color = burst.color;
        color.a *= 1f - age;
        for (int i = 0; i < sparks; i++)
        {
            float angle = (i + age * 0.08f) * (2f * Mathf.PI / sparks) + burst.time;
            Vector3 radial = _camera.right * Mathf.Cos(angle) + _camera.up * Mathf.Sin(angle);
            Vector3 dir = shot ? (burst.axis + radial * 0.52f).normalized : radial;
            Vector3 side = Vector3.Cross(dir, _camera.forward).normalized;
            float length = burst.size * (i % 2 == 0 ? 1f : 0.58f);
            Vector3 start = burst.point + dir * (length * age * age);
            Vector3 end = start + dir * (length * (1f - age));
            Vector3 width = side * (burst.size * 0.078f * (1f - age));
            Add(start - width, color, 0f, 2f);
            Add(start + width, color, 0f, 3f);
            Add(end, color, 1f, 2f);
            Add(end, color, 1f, 3f);
            Quad();
        }
    }

    private void Add(Vector3 world, Color tint, float x, float y)
    {
        _vertices.Add(transform.InverseTransformPoint(world));
        _colors.Add(tint);
        _uv.Add(new Vector2(x, y));
    }

    private void Quad(int gap = 0)
    {
        int start = _vertices.Count - 4 - gap;
        _indices.Add(start);
        _indices.Add(start + 1);
        _indices.Add(start + 2 + gap);
        _indices.Add(start + 2 + gap);
        _indices.Add(start + 1);
        _indices.Add(start + 3 + gap);
    }
}
