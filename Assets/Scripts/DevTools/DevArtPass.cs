#if UNITY_EDITOR || DEBUG
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

/// <summary>후처리 뒤, 화면 UI를 그리기 전에 화풍을 입힌다.</summary>
internal sealed class DevArtPass : ScriptableRenderPass
{
    private static readonly int SourceId = Shader.PropertyToID("_BlitTexture");
    private static readonly int DepthId = Shader.PropertyToID("_StyleDepth");
    private static readonly int ScaleId = Shader.PropertyToID("_BlitScaleBias");
    private readonly MaterialPropertyBlock _properties = new();

    private sealed class PassData
    {
        public TextureHandle color, depth;
        public Material material;
        public MaterialPropertyBlock properties;
    }

    public Material Material { get; set; }

    public DevArtPass()
    {
        renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing;
        requiresIntermediateTexture = true;
        ConfigureInput(ScriptableRenderPassInput.Depth);
    }

    public override void RecordRenderGraph(RenderGraph graph, ContextContainer frameData)
    {
        var resources = frameData.Get<UniversalResourceData>();
        if (resources.isActiveTargetBackBuffer) return;

        // 미리 복사된 깊이에는 나중에 그리는 튜토리얼 바닥이 빠질 수 있다.
        TextureHandle depth = resources.cameraDepth;
        if (!depth.IsValid() || graph.GetTextureDesc(depth).msaaSamples != MSAASamples.None)
            depth = resources.cameraDepthTexture;
        if (!depth.IsValid()) return;

        TextureHandle source = resources.activeColorTexture;
        var desc = graph.GetTextureDesc(source);
        desc.name = "Dev Art Color";
        desc.clearBuffer = false;
        TextureHandle target = graph.CreateTexture(desc);
        using (var pass = graph.AddRasterRenderPass<PassData>("Dev Art Preview", out var data))
        {
            data.color = source;
            data.depth = depth;
            data.material = Material;
            data.properties = _properties;
            pass.UseTexture(source);
            pass.UseTexture(depth);
            pass.SetRenderAttachment(target, 0, AccessFlags.Write);
            pass.SetRenderFunc(static (PassData d, RasterGraphContext ctx) =>
            {
                d.properties.Clear();
                d.properties.SetTexture(SourceId, d.color);
                d.properties.SetTexture(DepthId, d.depth);
                d.properties.SetVector(ScaleId, new Vector4(1, 1, 0, 0));
                ctx.cmd.DrawProcedural(Matrix4x4.identity, d.material, 0, MeshTopology.Triangles, 3, 1, d.properties);
            });
        }
        resources.cameraColor = target;
    }
}
#endif
