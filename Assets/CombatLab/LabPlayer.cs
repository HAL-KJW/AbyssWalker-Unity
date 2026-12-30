using UnityEngine;

namespace CombatLab
{
    [RequireComponent(typeof(CharacterController), typeof(LabControls), typeof(LabAim))]
    public sealed class LabPlayer : MonoBehaviour
    {
        [SerializeField] private FatherLocomotion pose;
        [SerializeField, Min(0)] private float speed = 6;
        [Header("회피")]
        [SerializeField, Min(0)] private float distance = 4;
        [SerializeField, Min(.01f)] private float duration = .32f, recharge = 2;
        [SerializeField, Min(0)] private float protection = .25f;
        [SerializeField, Min(1)] private int capacity = 2;
        private const float Epsilon = .00001f;
        private CharacterController motor;
        private Vector3 origin, dash;
        private float remaining, cooldown;
        public LabControls Controls { get; private set; }
        public LabAim Aim { get; private set; }
        public int Charges { get; private set; }
        public float Refill => Charges < capacity ? 1 - cooldown / recharge : 0;
        public bool Dodging => remaining > 0;
        public bool Invulnerable => Dodging && duration - remaining < protection - Epsilon;
        public Command Last { get; private set; }
        public event System.Action<Command> Accepted;

        private void Awake()
        {
            motor = GetComponent<CharacterController>();
            Controls = GetComponent<LabControls>();
            Aim = GetComponent<LabAim>();
            origin = transform.position;
            GetComponent<RoomOcclusion>().SetTarget(transform);
        }

        private void Start() => Restart();

        private void Restart()
        {
            motor.enabled = false;
            transform.position = origin;
            motor.enabled = true;
            Controls.Clear();
            remaining = cooldown = 0;
            Charges = capacity;
            Last = Command.None;
            Aim.ResetView();
            pose.ResetPose(Aim.Direction);
            Accepted?.Invoke(Command.Restart);
        }

        private void Update()
        {
            if (!Controls.Active) return;
            if (Controls.Restart) { Restart(); return; }
            float dt = Time.deltaTime;
            Aim.Track(Controls, dt);
            Vector3 before = transform.position;
            Advance(Aim.World(Controls.Movement), dt);
            Vector3 moved = transform.position - before;
            if (moved != Vector3.zero) Aim.Resolve(Controls);
            pose.Tick(Aim.Direction, Dodging ? dash : moved.normalized,
                Dodging ? 1 - remaining / duration : -1, moved.magnitude, dt);
        }

        private void Advance(Vector3 direction, float dt)
        {
            while (true)
            {
                while (!Dodging)
                {
                    Command key = Controls.Take(Charges > 0);
                    if (key == Command.None) break;
                    Last = key;
                    if (key == Command.Dodge)
                    {
                        dash = direction == Vector3.zero ? -Aim.Direction : direction.normalized;
                        remaining = duration;
                        if (Charges == capacity) cooldown = recharge;
                        Charges--;
                    }
                    Accepted?.Invoke(key);
                }
                if (dt <= 0) break;
                // 종료와 재충전 경계에서 시간을 나눠 남은 프레임도 사용한다.
                float step = Dodging ? Mathf.Min(dt, remaining) : dt;
                if (Charges < capacity) step = Mathf.Min(step, cooldown);
                Vector3 velocity = Dodging ? dash * (distance / duration) : direction * speed;
                if (velocity != Vector3.zero) motor.Move(velocity * step);
                remaining = Mathf.Max(0, remaining - step);
                if (remaining < Epsilon) remaining = 0;
                if (Charges < capacity && (cooldown -= step) <= Epsilon)
                {
                    Charges++;
                    cooldown = Charges < capacity ? recharge : 0;
                }
                Controls.Advance(step);
                dt -= step;
            }
        }
    }
}
