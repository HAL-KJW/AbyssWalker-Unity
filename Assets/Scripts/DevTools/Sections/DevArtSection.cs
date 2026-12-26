#if UNITY_EDITOR || DEBUG
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>메뉴를 닫아도 공용 게임 카메라에만 화풍을 유지한다.</summary>
public sealed class DevArtSection : DevSection
{
    private Camera _camera;
    private UniversalAdditionalCameraData _cameraData;
    private DevArtPass _pass;
    private DevRoomPreview _preview;

    public DevRoomLooks.Preset CurrentLook => _preview != null ? _preview.Current : null;
    public bool IsOriginal => CurrentLook == null && _pass.Material == null;

    protected override void Build()
    {
        _pass = new DevArtPass();
        _camera = Core.View.GetComponent<Camera>();
        _cameraData = Core.View.GetComponent<UniversalAdditionalCameraData>();
        Add("원본 (끄기)", ResetPreview, () => IsOriginal);
        foreach (var style in Data.artStyles)
        {
            Material material = style.material;
            Add(style.label, () => Select(material),
                () => material != null && _pass.Material == material,
                () => material != null && material.shader.isSupported && _cameraData != null);
        }
    }

    public void ResetPreview() => Select(null);

    public void ShowRoomLook(DevRoomLooks.Preset preset)
    {
        var dungeon = DungeonManager.Instance;
        if (CurrentLook == preset || dungeon == null || !dungeon.CanJump ||
            dungeon.CurrentRoomPrefab != Data.roomLooks.room) return;

        ResetPreview();
        if (_preview == null || _preview.gameObject != dungeon.CurrentRoom.gameObject)
            _preview = dungeon.CurrentRoom.gameObject.AddComponent<DevRoomPreview>();
        _preview.Show(Data.roomLooks, preset, Core.Player.Loadout, _camera);
    }

    private void Select(Material material)
    {
        if (_preview != null) _preview.Clear();
        if (_pass.Material == material) return;
        if (_pass.Material == null)
            RenderPipelineManager.beginCameraRendering += Render;
        else if (material == null)
            RenderPipelineManager.beginCameraRendering -= Render;

        _pass.Material = material;
    }

    private void Render(ScriptableRenderContext context, Camera camera)
    {
        if (camera == _camera && _cameraData != null && _pass.Material != null)
            _cameraData.scriptableRenderer.EnqueuePass(_pass);
    }

    private void OnDestroy()
    {
        RenderPipelineManager.beginCameraRendering -= Render;
        if (_preview != null) _preview.Clear();
    }
}
#endif
