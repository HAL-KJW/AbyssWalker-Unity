using UnityEngine;

/// <summary>
/// 몸은 바닥을 기준으로 회전하고 총구는 발사 시점의 커서를 조준한다.
/// </summary>
public class PlayerRotator : MonoBehaviour, IRangedAim
{
    [SerializeField] private float rotationSpeed = 10f;

    [Tooltip("총구나 플레이어에 너무 가까우면 총구 정면으로 발사")]
    [SerializeField, Min(0f)] private float minAimDistance = 0.5f;
    [Tooltip("조준을 막는 레이어. 비워 두면 Default와 Destructible")]
    [SerializeField] private LayerMask aimBlockers;

    private int _enemyMask;
    private Camera _mainCamera;
    private Plane _groundPlane = new Plane(Vector3.up, Vector3.zero);

    private void Start()
    {
        _mainCamera = Camera.main;
        _enemyMask = LayerMask.GetMask("Enemy");
        if (aimBlockers.value == 0) aimBlockers = LayerMask.GetMask("Default", "Destructible");
    }

    // 몸 회전과 별개로 매 발의 총구와 커서를 사용한다.
    public Quaternion GetShotRotation(Transform muzzle)
    {
        if (_mainCamera == null || !InputReader.TryReadMousePosition(out Vector2 cursor)
            || !_mainCamera.pixelRect.Contains(cursor)) return muzzle.rotation;

        Ray ray = _mainCamera.ScreenPointToRay(cursor);
        Vector3 origin = muzzle.position;
        Plane plane = new Plane(Vector3.up, origin);
        if (!plane.Raycast(ray, out float distance)) return muzzle.rotation;

        if (!TryGetExposedEnemyPoint(ray, origin, out Vector3 point))
            point = ray.GetPoint(distance);

        Vector3 direction = point - origin;
        Vector3 fromPlayer = CalculateLookDirection(point);
        float minSqr = minAimDistance * minAimDistance;
        Vector3 horizontal = new Vector3(direction.x, 0f, direction.z);
        // 몸이 도는 중에도 먼 반대편 목표는 허용한다.
        if (fromPlayer.sqrMagnitude <= minSqr || horizontal.sqrMagnitude <= minSqr
            || Vector3.Dot(fromPlayer, horizontal) <= 0f) return muzzle.rotation;

        return Quaternion.LookRotation(direction);
    }

    private bool TryGetExposedEnemyPoint(Ray ray, Vector3 origin, out Vector3 point)
    {
        point = default;
        if (!Physics.Raycast(ray, out RaycastHit hit, _mainCamera.farClipPlane,
                _enemyMask | aimBlockers.value, QueryTriggerInteraction.Ignore)) return false;
        if ((_enemyMask & (1 << hit.collider.gameObject.layer)) == 0) return false;

        // 총구가 기둥 안에 들어간 경우도 잡도록 적 표면에서 검사한다.
        if (Physics.Linecast(hit.point, origin, aimBlockers, QueryTriggerInteraction.Ignore)) return false;

        point = hit.point;
        return true;
    }

    /// <summary>
    /// 마우스 화면 좌표를 받아 바닥 기준으로 회전
    /// </summary>
    public void RotateTowardsMouse(Vector2 mouseScreenPosition)
    {
        Vector3 worldPoint;
        if (!TryGetMouseWorldPosition(mouseScreenPosition, out worldPoint)) return;

        Vector3 lookDirection = CalculateLookDirection(worldPoint);
        if (lookDirection.sqrMagnitude < 0.001f) return;

        ApplyRotation(lookDirection);
    }

    /// <summary>
    /// 화면 좌표를 바닥 평면에 Raycast하여 월드 좌표로 변환
    /// </summary>
    private bool TryGetMouseWorldPosition(Vector2 screenPosition, out Vector3 worldPosition)
    {
        worldPosition = Vector3.zero;
        if (_mainCamera == null) return false;
        Ray ray = _mainCamera.ScreenPointToRay(screenPosition);

        float distance;
        if (_groundPlane.Raycast(ray, out distance))
        {
            worldPosition = ray.GetPoint(distance);
            return true;
        }
        return false;
    }

    private Vector3 CalculateLookDirection(Vector3 targetWorldPosition)
    {
        Vector3 direction = targetWorldPosition - transform.position;
        direction.y = 0f;
        return direction;
    }

    /// <summary>
    /// Slerp방식을사용(부드러운 회전)
    /// </summary>
    private void ApplyRotation(Vector3 lookDirection)
    {
        Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
            );
    }
}
