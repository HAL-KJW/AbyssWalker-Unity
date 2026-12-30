using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CombatLab
{
    public enum Command { None, Fire, Slash, Link, Dodge, Reload, Restart }

    // 장치 이벤트가 도착한 순서대로 한 번씩 기록한다.
    public sealed class LabControls : MonoBehaviour
    {
        [SerializeField] private string up = "w", left = "a", down = "s", right = "d";
        [SerializeField] private string[] primary = { "<Mouse>/leftButton", "<Mouse>/rightButton",
            "<Keyboard>/q", "<Keyboard>/space", "<Keyboard>/r", "<Keyboard>/f2" };
        [SerializeField] private string[] pad = { "<Gamepad>/rightTrigger", "<Gamepad>/leftTrigger",
            "<Gamepad>/rightShoulder", "<Gamepad>/leftShoulder", "<Gamepad>/buttonWest", "<Gamepad>/start" };
        [SerializeField, Min(0)] private float attackWindow = .2f, skillWindow = .3f;

        private readonly List<(Command key, double until)> pending = new(32);
        private readonly InputActionMap map = new("CombatLab");
        private InputAction move, stick, pointer;
        private readonly InputAction[] buttons = new InputAction[(int)Command.Restart + 1];
        private readonly bool[] blocked = new bool[(int)Command.Restart + 1];
        private bool resuming;
        private bool focused = true;
        public bool Active => focused && isActiveAndEnabled;
        public bool Pad { get; private set; }
        public bool Held => Active && !resuming && !blocked[(int)Command.Fire] && buttons[(int)Command.Fire].IsPressed();
        public Vector2 Movement => Vector2.ClampMagnitude(move.ReadValue<Vector2>(), 1);
        public Vector2 Cursor => Pad ? stick.ReadValue<Vector2>() : pointer.ReadValue<Vector2>();
        public bool Restart { get; private set; }
        public double Clock { get; private set; }

        private void Awake()
        {
            move = map.AddAction("Move", InputActionType.Value);
            move.AddCompositeBinding("2DVector").With("Up", "<Keyboard>/" + up)
                .With("Down", "<Keyboard>/" + down).With("Left", "<Keyboard>/" + left)
                .With("Right", "<Keyboard>/" + right);
            move.AddBinding("<Gamepad>/leftStick");
            stick = map.AddAction("Stick", InputActionType.Value, "<Gamepad>/rightStick");
            pointer = map.AddAction("Pointer", InputActionType.Value, "<Mouse>/position");
            move.performed += SelectDevice;
            stick.performed += SelectDevice;
            pointer.performed += SelectDevice;
            for (int i = 0; i < (int)Command.Restart; i++)
            {
                var key = (Command)(i + 1);
                var action = map.AddAction(key.ToString(), InputActionType.Button, primary[i]);
                action.AddBinding(pad[i]);
                action.performed += context =>
                {
                    if (!Active || resuming || blocked[(int)key]) return;
                    SelectDevice(context);
                    if (key == Command.Restart) Restart = true;
                    else
                    {
                        bool skill = key == Command.Dodge || key == Command.Link;
                        pending.Add((key, Clock + (skill ? skillWindow : attackWindow)));
                    }
                };
                buttons[(int)key] = action;
                action.canceled += _ => blocked[(int)key] = false;
            }
        }

        private void SelectDevice(InputAction.CallbackContext context)
        {
            if (Active) Pad = context.control.device is Gamepad;
        }

        private void OnEnable() => map.Enable();
        private void OnDisable()
        {
            InputSystem.onAfterUpdate -= CheckResume;
            resuming = false;
            map.Disable();
            Clear();
        }
        private void OnDestroy() => map.Dispose();
        private void OnApplicationFocus(bool value)
        {
            if (focused == value) return;
            focused = value;
            Clear();
            InputSystem.onAfterUpdate -= CheckResume;
            resuming = value && isActiveAndEnabled;
            if (resuming) InputSystem.onAfterUpdate += CheckResume;
        }

        // 복귀 직후 동기화된 누름은 손을 뗀 다음부터 받는다.
        private void CheckResume()
        {
            if (UnityEngine.InputSystem.LowLevel.InputState.currentUpdateType !=
                UnityEngine.InputSystem.LowLevel.InputUpdateType.Dynamic) return;
            for (int i = 1; i < buttons.Length; i++) blocked[i] = buttons[i].IsPressed();
            resuming = false;
            InputSystem.onAfterUpdate -= CheckResume;
        }

        public void Clear()
        {
            pending.Clear();
            Restart = false;
        }

        public void Advance(float seconds) => Clock += seconds;

        public Command Take(bool canDodge)
        {
            int best = -1, rank = 0;
            for (int i = pending.Count - 1; i >= 0; i--)
            {
                var entry = pending[i];
                if (Clock > entry.until + .000001)
                {
                    pending.RemoveAt(i);
                    if (best > i) best--;
                    continue;
                }
                int priority = entry.key switch
                {
                    Command.Dodge => canDodge ? 4 : 0,
                    Command.Link => 3,
                    Command.Reload => 1,
                    _ => 2
                };
                if (priority > rank) { best = i; rank = priority; }
            }
            if (best < 0) return Command.None;
            Command result = pending[best].key;
            pending.RemoveAt(best);
            return result;
        }
    }
}
