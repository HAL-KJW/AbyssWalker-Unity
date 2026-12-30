using UnityEngine;
using UnityEngine.InputSystem;

// 독립 조작 씬에서만 입력과 이동을 처리한다.
[RequireComponent(typeof(CharacterController))]
public sealed class FatherMovement : MonoBehaviour
{
    [SerializeField] private Camera view;
    [SerializeField] private FatherLocomotion pose;
    [SerializeField] private RoomOcclusion occlusion;
    [Header("이동과 조준")]
    [SerializeField, Min(0)] private float speed = 6f;
    [SerializeField, Min(0)] private float aimHeight = 1.25f;
    [SerializeField, Min(0)] private float lead = 2f;
    [SerializeField, Min(0.01f)] private float leadRange = 7f;
    [SerializeField, Min(0.01f)] private float cameraResponse = 9f;
    [SerializeField, Min(0)] private float aimDeadZone = 0.08f;
    [Header("회피")]
    [SerializeField, Min(0)] private float distance = 4f;
    [SerializeField, Min(0.01f)] private float duration = 0.32f;
    [SerializeField, Min(0)] private float protection = 0.25f;
    [SerializeField, Min(1)] private int capacity = 2;
    [SerializeField, Min(0.01f)] private float recharge = 2f;
    [SerializeField, Min(0)] private float buffer = 0.3f;
    [Header("키")]
    [SerializeField] private Key up = Key.W, left = Key.A, down = Key.S, right = Key.D;
    [SerializeField] private Key dodge = Key.Space, reset = Key.R;

    // 경계에서 부동소수점 오차로 한 프레임 더 기다리지 않게 한다.
    private const float TimeTolerance = 0.00001f;
    private CharacterController motor;
    private Vector3 origin, offset, screenRight, screenUp, cameraLead;
    private Vector3 dashDirection;
    private float remaining, cooldown, queued;
    private bool focused = true, waitForRelease;
    public int Charges { get; private set; }
    public float Refill => Charges < capacity ? 1f - cooldown / recharge : 0f;
    public bool Dodging => remaining > 0;
    public bool Invulnerable => Dodging && duration - remaining < protection - TimeTolerance;
    public Vector3 Aim { get; private set; }

    private void Awake()
    {
        motor = GetComponent<CharacterController>();
        origin = transform.position;
        offset = view.transform.position - origin;
        screenRight = Vector3.ProjectOnPlane(view.transform.right, Vector3.up).normalized;
        screenUp = Vector3.Cross(screenRight, Vector3.up);
        occlusion.SetTarget(transform);
    }

    private void Start() => ResetTrial();

    private void OnApplicationFocus(bool value)
    {
        focused = value;
        queued = -1f;
        waitForRelease = true;
    }

    private void ResetTrial()
    {
        motor.enabled = false;
        transform.position = origin;
        motor.enabled = true;
        cameraLead = Vector3.zero;
        view.transform.position = origin + offset;
        Aim = screenUp;
        remaining = cooldown = 0;
        Charges = capacity;
        queued = -1f;
        waitForRelease = true;
        pose.ResetPose(Aim);
    }

    private void Update()
    {
        Keyboard keys = Keyboard.current;
        if (!focused || keys == null) return;
        if (keys[reset].wasPressedThisFrame)
        {
            ResetTrial();
            return;
        }

        Vector3 direction = screenRight * (keys[right].ReadValue() - keys[left].ReadValue())
                          + screenUp * (keys[up].ReadValue() - keys[down].ReadValue());
        direction.Normalize();
        float dt = Time.deltaTime;
        UpdateAim(dt);
        if (!keys[dodge].isPressed || keys[dodge].wasReleasedThisFrame) waitForRelease = false;
        if (!waitForRelease && keys[dodge].wasPressedThisFrame)
        {
            queued = buffer;
            waitForRelease = true;
        }

        Vector3 before = transform.position;
        Advance(direction, dt);
        Vector3 moved = transform.position - before;
        pose.Tick(Aim, Dodging ? dashDirection : moved.normalized,
            Dodging ? 1f - remaining / duration : -1f, moved.magnitude, dt);
        view.transform.position = transform.position + offset + cameraLead;
    }

    private void UpdateAim(float dt)
    {
        Mouse mouse = Mouse.current;
        if (mouse == null) return;
        Ray ray = view.ScreenPointToRay(mouse.position.ReadValue());
        // 이전 프레임의 화면 이동을 빼서 커서가 스스로 밀리지 않게 한다.
        ray.origin -= cameraLead;
        Vector3 center = transform.position + Vector3.up * aimHeight;
        if (!new Plane(Vector3.up, center).Raycast(ray, out float t)) return;
        Vector3 target = ray.GetPoint(t) - center;
        target.y = 0;
        Vector3 desired = Vector3.ClampMagnitude(target / leadRange, 1f) * lead;
        cameraLead = Vector3.Lerp(cameraLead, desired, 1f - Mathf.Exp(-cameraResponse * dt));
        // 이번 화면에서 커서가 가리킬 실제 지점으로 조준한다.
        target += cameraLead;
        if (target.sqrMagnitude > aimDeadZone * aimDeadZone) Aim = target.normalized;
    }

    // 한 프레임 안에서도 회피 종료와 충전 시점에서 이동을 나눈다.
    private void Advance(Vector3 direction, float dt)
    {
        while (dt > 0)
        {
            if (queued >= -TimeTolerance && !Dodging && Charges > 0)
            {
                dashDirection = direction == Vector3.zero ? -Aim : direction;
                remaining = duration;
                if (Charges == capacity) cooldown = recharge;
                Charges--;
                queued = -1f;
            }

            float step = Dodging ? Mathf.Min(dt, remaining) : dt;
            if (Charges < capacity) step = Mathf.Min(step, cooldown);
            Vector3 velocity = Dodging ? dashDirection * (distance / duration) : direction * speed;
            if (velocity != Vector3.zero) motor.Move(velocity * step);
            remaining -= step;
            if (remaining < TimeTolerance) remaining = 0;
            if (Charges < capacity)
            {
                cooldown -= step;
                if (cooldown <= TimeTolerance)
                {
                    Charges++;
                    cooldown = Charges < capacity ? recharge : 0;
                }
            }
            queued -= step;
            dt -= step;
        }
    }
}
