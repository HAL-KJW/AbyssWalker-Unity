using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 화면 HUD에서 플레이어 머리 위에 장전 진행률을 그린다.
/// </summary>
[DefaultExecutionOrder(100)]
public class ReloadGauge : Graphic
{
    [SerializeField] private WeaponSystem weaponSystem;
    [SerializeField] private Camera viewCamera;
    [SerializeField] private float height = 1.6f;
    [SerializeField, Min(1f)] private float thickness = 5f;
    [SerializeField, Min(0f)] private float outline = 2f;
    [SerializeField] private Color trackColor = new Color(0.03f, 0.04f, 0.06f, 0.85f);
    [SerializeField, Range(12, 128)] private int segments = 64;

    private float _progress = -1f;

    private void LateUpdate()
    {
        RangedWeapon gun = weaponSystem != null ? weaponSystem.Ranged : null;
        if (gun == null || !gun.IsReloading || !gun.isActiveAndEnabled
            || weaponSystem.CurrentWeapon != gun || !weaponSystem.isActiveAndEnabled
            || viewCamera == null || !viewCamera.isActiveAndEnabled)
        {
            SetProgress(-1f);
            return;
        }

        Vector3 point = viewCamera.WorldToScreenPoint(weaponSystem.transform.position + Vector3.up * height);
        if (point.z <= 0f)
        {
            SetProgress(-1f);
            return;
        }

        rectTransform.position = new Vector3(point.x, point.y, 0f);
        SetProgress(gun.ReloadProgress);
    }

    private void SetProgress(float progress)
    {
        if (_progress == progress) return;
        _progress = progress;
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        if (_progress < 0f) return;

        Rect rect = rectTransform.rect;
        float radius = Mathf.Min(rect.width, rect.height) * 0.5f;
        float width = Mathf.Min(thickness + 2f * outline, radius * 0.8f);
        float border = Mathf.Min(outline, width * 0.4f);
        AddArc(mesh, rect.center, radius, radius - width, 1f, trackColor);
        AddArc(mesh, rect.center, radius - border, radius - width + border, _progress, color);
    }

    // 12시부터 시계 방향으로 바깥쪽과 안쪽 정점을 잇는다.
    private void AddArc(VertexHelper mesh, Vector2 center, float outer, float inner, float fill, Color32 tint)
    {
        if (fill <= 0f) return;
        int steps = Mathf.CeilToInt(segments * fill);
        for (int i = 0; i <= steps; i++)
        {
            float angle = Mathf.PI * 2f * fill * i / steps;
            Vector2 direction = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle));
            int index = mesh.currentVertCount;
            mesh.AddVert(center + direction * outer, tint, Vector2.zero);
            mesh.AddVert(center + direction * inner, tint, Vector2.zero);
            if (i == 0) continue;
            mesh.AddTriangle(index - 2, index, index - 1);
            mesh.AddTriangle(index - 1, index, index + 1);
        }
    }
}
