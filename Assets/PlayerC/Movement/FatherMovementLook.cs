using UnityEngine;
#if UNITY_EDITOR || DEBUG
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
#endif

[RequireComponent(typeof(Camera))]
public sealed class FatherMovementLook : MonoBehaviour
{
    [SerializeField] private Material filter;
#if UNITY_EDITOR || DEBUG
    private Camera view;
    private UniversalAdditionalCameraData data;
    private DevArtPass pass;

    private void OnEnable()
    {
        view = GetComponent<Camera>();
        data = view.GetUniversalAdditionalCameraData();
        pass = new DevArtPass { Material = filter };
        RenderPipelineManager.beginCameraRendering += Render;
    }

    private void Render(ScriptableRenderContext context, Camera camera)
    {
        if (camera == view) data.scriptableRenderer.EnqueuePass(pass);
    }

    private void OnDisable() => RenderPipelineManager.beginCameraRendering -= Render;
#endif
}
