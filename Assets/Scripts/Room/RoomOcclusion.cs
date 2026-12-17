using UnityEngine;

/// <summary>카메라와 주인공 사이에 있는 환경만 흐리게 한다.</summary>
public sealed class RoomOcclusion : MonoBehaviour
{
    private static readonly int FocusId = Shader.PropertyToID("_RoomFocus");
    [SerializeField, Min(0f)] private float radius = 1.2f;
    private Transform _target;

    public void SetTarget(Transform target) => _target = target;

    private void LateUpdate()
    {
        if (_target == null) return;
        Vector3 p = _target.position;
        Shader.SetGlobalVector(FocusId, new Vector4(p.x, p.y, p.z, radius));
    }

    private void OnDisable() => Shader.SetGlobalVector(FocusId, Vector4.zero);
}
