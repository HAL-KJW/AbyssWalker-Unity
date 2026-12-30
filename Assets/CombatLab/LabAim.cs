using UnityEngine;

namespace CombatLab
{
    public sealed class LabAim : MonoBehaviour
    {
        [SerializeField] private Camera view;
        [SerializeField] private LabTarget[] targets;
        [SerializeField] private LayerMask sight = Physics.DefaultRaycastLayers;
        [SerializeField, Min(0)] private float height = 1.25f, lead = 2, deadZone = .08f;
        [SerializeField, Min(.01f)] private float range = 7, response = 9;
        private Vector3 offset, right, up, shift, padDirection;
        private float elapsed;
        public Vector3 Direction { get; private set; }
        public Vector3 Point { get; private set; }
        public LabTarget Target { get; private set; }

        private void Awake()
        {
            offset = view.transform.position - transform.position;
            right = Vector3.ProjectOnPlane(view.transform.right, Vector3.up).normalized;
            up = Vector3.Cross(right, Vector3.up);
        }

        public Vector3 World(Vector2 axis) => right * axis.x + up * axis.y;

        public void ResetView()
        {
            elapsed = 0;
            shift = Vector3.zero;
            Direction = padDirection = up;
            Target = null;
            Point = transform.position + Vector3.up * height + up * range;
            view.transform.position = transform.position + offset;
            foreach (var target in targets) target.Place(0);
        }

        public void Track(LabControls input, float dt)
        {
            elapsed += dt;
            foreach (var target in targets) target.Place(elapsed);
            Physics.SyncTransforms();
            Vector3 center = transform.position + Vector3.up * height;
            Vector3 delta;
            if (input.Pad) delta = World(input.Cursor) * range;
            else
            {
                Ray ray = view.ScreenPointToRay(input.Cursor);
                ray.origin -= shift;
                if (!new Plane(Vector3.up, center).Raycast(ray, out float t)) return;
                delta = ray.GetPoint(t) - center;
                delta.y = 0;
            }
            Vector3 desired = Vector3.ClampMagnitude(delta / range, 1) * lead;
            shift = Vector3.Lerp(shift, desired, 1 - Mathf.Exp(-response * dt));
            Resolve(input);
        }

        public void Resolve(LabControls input)
        {
            view.transform.position = transform.position + offset + shift;
            Vector3 center = transform.position + Vector3.up * height;
            Target = null;
            if (input.Pad)
            {
                if (input.Cursor != Vector2.zero) padDirection = World(input.Cursor).normalized;
                Direction = padDirection;
                Point = center + Direction * range;
                return;
            }

            // 1차 충돌이 표적일 때만 몸을 잡는다. 가려졌으면 조준 높이 평면을 쓴다.
            Ray ray = view.ScreenPointToRay(input.Cursor);
            if (!new Plane(Vector3.up, center).Raycast(ray, out float t)) return;
            Point = ray.GetPoint(t);
            if (Physics.Raycast(ray, out var hit, view.farClipPlane, sight, QueryTriggerInteraction.Collide))
            {
                foreach (var target in targets)
                {
                    if (hit.transform != target.transform) continue;
                    Target = target;
                    Point = hit.point;
                    break;
                }
            }
            Vector3 flat = Vector3.ProjectOnPlane(Point - center, Vector3.up);
            if (flat.sqrMagnitude > deadZone * deadZone) Direction = flat.normalized;
        }
    }
}
