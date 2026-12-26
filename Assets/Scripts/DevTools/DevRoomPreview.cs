#if UNITY_EDITOR || DEBUG
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>비교 중인 방과 함께 사라진다. 공유 에셋에는 쓰지 않는다.</summary>
public sealed class DevRoomPreview : MonoBehaviour
{
    private readonly Dictionary<Material, Material> _copies = new();
    private readonly Dictionary<Renderer, Material[]> _originals = new();
    private readonly List<Renderer> _renderers = new();
    private readonly List<Material> _materials = new();
    private readonly HashSet<Material> _characters = new();

    private Light _sun;
    private Quaternion _rotation;
    private Color _color;
    private float _intensity, _strength;
    private LightShadows _shadows;
    private EnemyPool _pool;
    private PlayerLoadout _loadout;
    private Camera _camera;
    private UniversalAdditionalCameraData _cameraData;
    private RenderObjectsPass _contour;

    public DevRoomLooks.Preset Current { get; private set; }

    public void Show(DevRoomLooks set, DevRoomLooks.Preset preset, PlayerLoadout loadout, Camera camera)
    {
        if (Current == preset) return;
        Clear();
        if (!preset.keepLighting && RenderSettings.sun == null) return;

        Current = preset;
        if (!preset.keepLighting) ApplyLighting(set, preset);
        if (preset.character.IsKeywordEnabled("_COLOR_COMIC") && preset.character.GetFloat("_Width") > 0 &&
            camera != null && camera.TryGetComponent(out _cameraData))
        {
            _camera = camera;
            _contour ??= new RenderObjectsPass("다크 코믹스 외곽선", RenderPassEvent.AfterRenderingOpaques,
                new[] { "AWComicContour" }, RenderQueueType.Opaque, camera.cullingMask,
                new RenderObjects.CustomCameraSettings());
            RenderPipelineManager.beginCameraRendering += DrawContours;
        }

        Stone(set.floor, true);
        foreach (var source in set.masonry) Stone(source, false);
        // 캐릭터와 장비는 실제로 등장한 재질만 만든다.
        _characters.UnionWith(set.characters);

        ApplyTo(transform);
        _loadout = loadout;
        _loadout.OnChanged += ApplyPlayer;
        ApplyPlayer();
        _pool = EnemyPool.Instance;
        if (_pool != null)
        {
            // 대기 중인 적도 바꿔 두면 풀에서 다시 나올 때 그대로 쓴다.
            ApplyTo(_pool.transform);
            _pool.Created += ApplyEnemy;
        }
    }

    private void DrawContours(ScriptableRenderContext context, Camera camera)
    {
        if (camera == _camera && _cameraData != null)
            _cameraData.scriptableRenderer.EnqueuePass(_contour);
    }

    private void ApplyLighting(DevRoomLooks set, DevRoomLooks.Preset preset)
    {
        _sun = RenderSettings.sun;
        _rotation = _sun.transform.localRotation;
        _color = _sun.color;
        _intensity = _sun.intensity;
        _shadows = _sun.shadows;
        _strength = _sun.shadowStrength;

        _sun.transform.rotation = transform.rotation * Quaternion.Euler(preset.sunAngles.x, preset.sunAngles.y, 0);
        _sun.color = preset.sunColor;
        _sun.intensity = preset.intensity;
        _sun.shadows = preset.shadows;
        _sun.shadowStrength = preset.shadowStrength;

        foreach (var source in set.ornaments)
            Copy(source, source).SetColor("_BaseColor", preset.inlay);
        foreach (var source in set.abyss)
        {
            var mat = Copy(source, source);
            mat.SetColor("_DarkMist", preset.darkMist);
            mat.SetColor("_MistColor", preset.mist);
            mat.SetColor("_StoneColor", source.GetColor("_StoneColor") * preset.cliff);
        }
    }

    private Material Copy(Material source, Material template)
    {
        var copy = new Material(template) { hideFlags = HideFlags.DontSave };
        _copies.Add(source, copy);
        return copy;
    }

    private Material Surface(Material source, Material template)
    {
        var mat = Copy(source, template);
        mat.mainTexture = Current.Resolve(source.mainTexture);
        mat.mainTextureScale = source.mainTextureScale;
        mat.mainTextureOffset = source.mainTextureOffset;
        mat.SetColor("_BaseColor", source.GetColor("_BaseColor"));
        mat.SetFloat("_Cull", source.GetFloat("_Cull"));
        if (Current.keepLighting) return mat;

        // 같은 광선이 바닥과 그 위의 물체를 지나가도록 방 좌표를 공유한다.
        float a = Current.angle * Mathf.Deg2Rad;
        Vector3 axis = transform.TransformDirection(Mathf.Sin(a), 0, Mathf.Cos(a));
        mat.SetVector("_BandAxis", new Vector4(axis.x, axis.y, axis.z, -Vector3.Dot(axis, transform.position)));
        mat.SetVector("_Bands", new Vector4(Current.bands.x, Current.bands.y, Current.bands.z, Current.width));
        mat.SetFloat("_GroundY", transform.position.y);
        return mat;
    }

    private void Stone(Material source, bool floor)
    {
        var mat = Surface(source, Current.stone);
        mat.SetFloat("_IsCourt", floor ? 1 : 0);
        mat.SetFloat("_Feather", source.GetFloat("_Feather"));
        mat.SetFloat("_Fade", source.GetFloat("_Fade"));
        if (Current.keepLighting)
        {
            // 바닥·계단의 그림자와 석함의 면 명암은 원래 값을 쓴다.
            mat.SetFloat("_ShadowStrength", source.GetFloat("_Receive") * source.GetFloat("_ShadowStrength"));
            mat.SetFloat("_Facet", source.GetFloat("_Facet"));
            mat.SetFloat("_FacetAmbient", source.GetFloat("_Ambient"));
        }
    }

    private Material Character(Material source)
    {
        var mat = Surface(source, Current.character);
        Texture mask = source.GetTexture("_MetallicGlossMap");
        mat.SetTexture("_MetallicGlossMap", mask);
        mat.SetTexture("_BumpMap", source.GetTexture("_BumpMap"));
        mat.SetFloat("_BumpScale", source.GetFloat("_BumpScale"));
        mat.SetFloat("_Metallic", mask != null ? 1 : source.GetFloat("_Metallic"));
        mat.SetFloat("_Smoothness", source.GetFloat("_Smoothness"));
        mat.SetShaderPassEnabled("SRPDefaultUnlit", _camera == null && mat.GetFloat("_Width") > 0);
        return mat;
    }

    private void ApplyPlayer() => ApplyTo(_loadout.transform);
    private void ApplyEnemy(EnemyController enemy) => ApplyTo(enemy.transform);

    private void ApplyTo(Transform root)
    {
        root.GetComponentsInChildren(true, _renderers);
        foreach (Renderer renderer in _renderers)
        {
            if (_originals.ContainsKey(renderer)) continue;
            renderer.GetSharedMaterials(_materials);
            Material[] original = null;
            for (int i = 0; i < _materials.Count; i++)
            {
                Material source = _materials[i];
                if (source == null) continue;
                if (!_copies.TryGetValue(source, out var copy))
                {
                    if (!_characters.Contains(source)) continue;
                    copy = Character(source);
                }
                original ??= _materials.ToArray();
                _materials[i] = copy;
            }
            if (original == null) continue;
            _originals.Add(renderer, original);
            renderer.SetSharedMaterials(_materials);
        }
        _materials.Clear();
        _renderers.Clear();
    }

    public void Clear()
    {
        if (Current == null) return;
        Current = null;
        RenderPipelineManager.beginCameraRendering -= DrawContours;
        _camera = null;
        _cameraData = null;
        if (_pool != null) _pool.Created -= ApplyEnemy;
        if (_loadout != null) _loadout.OnChanged -= ApplyPlayer;
        if (_sun != null)
        {
            _sun.transform.localRotation = _rotation;
            _sun.color = _color;
            _sun.intensity = _intensity;
            _sun.shadows = _shadows;
            _sun.shadowStrength = _strength;
            _sun = null;
        }
        foreach (var entry in _originals)
            if (entry.Key != null) entry.Key.sharedMaterials = entry.Value;
        _originals.Clear();
        _characters.Clear();
        foreach (Material mat in _copies.Values) Destroy(mat);
        _copies.Clear();
    }

    private void OnDisable() => Clear();
}
#endif
