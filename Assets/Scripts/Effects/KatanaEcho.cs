using UnityEngine;
using UnityEngine.Rendering;

// 순보 중에만 원래 스킨의 자세를 몇 장 뜨고 같은 메시를 다시 쓴다.
internal sealed class KatanaEcho
{
    private static readonly int Tint = Shader.PropertyToID("_EchoTint");
    private readonly SkinnedMeshRenderer _skin;
    private readonly Mesh[] _poses;
    private readonly Matrix4x4[] _matrices;
    private RenderParams _render;
    private Color _color;
    private int _count;
    private float _until, _spacing, _fadeStart, _interval, _fade;
    private Vector3 _origin;

    public KatanaEcho(SkinnedMeshRenderer skin, Material material, int count)
    {
        _skin = skin;
        _poses = new Mesh[count];
        _matrices = new Matrix4x4[count];
        for (int i = 0; i < count; i++)
        {
            _poses[i] = new Mesh { name = "KatanaEcho" };
            _poses[i].MarkDynamic();
        }
        _render = new RenderParams(material)
        {
            matProps = new MaterialPropertyBlock(),
            shadowCastingMode = ShadowCastingMode.Off,
            receiveShadows = false
        };
    }

    public void Begin(Color color, float duration, float distance, float hold, float opacity, float interval, float fade)
    {
        Clear();
        if (!_skin || opacity <= 0f || distance <= 0f) return;
        _color = color;
        _color.a = opacity;
        _origin = _skin.transform.position;
        _until = Time.time + duration;
        _spacing = distance / _poses.Length;
        _fadeStart = _until + hold;
        _interval = interval;
        _fade = fade;
    }

    public void Draw()
    {
        float now = Time.time;
        if (!_skin || (_count == 0 && now >= _until)) return;
        Matrix4x4 matrix = _skin.localToWorldMatrix;
        Vector3 position = matrix.GetPosition();
        if (now < _until && _count < _poses.Length)
        {
            float displacement = Vector3.Distance(_origin, position);
            if (displacement >= _count * _spacing &&
                (_count == 0 || position != _matrices[_count - 1].GetPosition()))
            {
                _skin.BakeMesh(_poses[_count]);
                _matrices[_count++] = matrix;
            }
        }
        if (_count == 0) return;
        // 순보가 끝날 때까지 모두 유지하고 출발점부터 차례로 지운다.
        float elapsed = now - _fadeStart;
        if (elapsed >= (_count - 1) * _interval + _fade)
        {
            Clear();
            return;
        }
        for (int i = 0; i < _count; i++)
        {
            float t = (elapsed - i * _interval) / _fade;
            if (t >= 1f) continue;
            float separation = Vector3.Distance(position, _matrices[i].GetPosition());
            if (separation < Mathf.Epsilon) continue;
            Color c = _color;
            c.a *= Mathf.SmoothStep(1f, 0f, t) * Mathf.Clamp01(separation / _spacing);
            if (c.a <= 0f) continue;
            _render.matProps.SetColor(Tint, c);
            for (int part = 0; part < _poses[i].subMeshCount; part++)
                Graphics.RenderMesh(_render, _poses[i], part, _matrices[i]);
        }
    }

    public void Clear()
    {
        _until = 0f;
        _count = 0;
    }

    public void Dispose()
    {
        foreach (var pose in _poses) Object.Destroy(pose);
    }
}
