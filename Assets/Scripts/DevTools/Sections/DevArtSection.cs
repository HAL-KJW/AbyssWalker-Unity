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
    private DevRoomPreview _combat;

    public DevRoomLooks.Preset CurrentLook => _preview != null ? _preview.Current : null;
    private DevRoomLooks.Preset ActiveCombat => _combat != null ? _combat.Current : null;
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
                () => material != null && _pass.Material == material && ActiveCombat == null,
                () => material != null && material.shader.isSupported && _cameraData != null);
        }
        if (Data.roomLooks == null) return;
        foreach (var preset in Data.roomLooks.presets)
        {
            if (preset.combatFilter == null || string.IsNullOrWhiteSpace(preset.combatLabel)) continue;
            Add(preset.combatLabel, () => Select(preset.combatFilter, preset),
                () => ActiveCombat == preset,
                () => _cameraData != null && preset.combatFilter.shader.isSupported &&
                    preset.character != null && preset.character.shader.isSupported &&
                    (preset.player == null || preset.player.shader.isSupported));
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

    private void Select(Material material, DevRoomLooks.Preset combat = null)
    {
        if (_preview != null) _preview.Clear();
        // 기본 필터와 전투 보강은 같은 필터 재질을 공유한다.
        if (ActiveCombat != combat)
        {
            if (combat == null) _combat.Clear();
            else
            {
                if (_combat == null) _combat = Core.gameObject.AddComponent<DevRoomPreview>();
                _combat.ShowCombat(Data.roomLooks, combat, Core.Player.Loadout);
            }
        }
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
        if (_combat != null) _combat.Clear();
    }
}
#endif
