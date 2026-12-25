using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 플레이어 입력을 읽어 다른 컴포넌트에 전달 (Input System)
/// 계속 눌리는 입력은 프로퍼티, 한 번 누르는 입력은 이벤트로 제공
/// </summary>
public class InputReader : MonoBehaviour
{
    public Vector2 MoveInput { get; private set; }      // (x: 좌우, y: 앞뒤)
    public Vector2 MousePosition { get; private set; }  // 마우스 화면 좌표
    public bool IsAttackPressed => _attackPressed && !IsAttackBlocked;
    public bool IsAttackBlocked { get; set; }           // 마우스가 메뉴 위에 있을 때
    public bool IsSprintPressed { get; private set; }

    public event Action OnSwapPressed;
    public event Action OnReloadPressed;
    public event Action OnDodgePressed;
    public event Action OnInteractPressed;

    private PlayerInputActions _inputActions;
    private bool _attackPressed;

    private void Awake()
    {
        _inputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        PlayerInputActions.PlayerActions player = _inputActions.Player;
        player.Move.performed += OnMove;
        player.Move.canceled += OnMove;
        player.Fire.performed += OnAttack;
        player.Fire.canceled += OnAttack;
        player.Sprint.performed += OnSprint;
        player.Sprint.canceled += OnSprint;
        player.Swap.performed += OnSwap;
        player.Reload.performed += OnReload;
        player.Dodge.performed += OnDodge;
        player.Interact.performed += OnInteract;
        _inputActions.Enable();
    }

    private void OnDisable()
    {
        // 메모리 누수 방지
        PlayerInputActions.PlayerActions player = _inputActions.Player;
        player.Move.performed -= OnMove;
        player.Move.canceled -= OnMove;
        player.Fire.performed -= OnAttack;
        player.Fire.canceled -= OnAttack;
        player.Sprint.performed -= OnSprint;
        player.Sprint.canceled -= OnSprint;
        player.Swap.performed -= OnSwap;
        player.Reload.performed -= OnReload;
        player.Dodge.performed -= OnDodge;
        player.Interact.performed -= OnInteract;
        _inputActions.Disable();
    }

    private void OnDestroy()
    {
        _inputActions.Dispose();
    }

    // 교체 첫발은 Update 전에 발사될 수 있다.
    public static bool TryReadMousePosition(out Vector2 position)
    {
        Mouse mouse = Mouse.current;
        position = mouse != null ? mouse.position.ReadValue() : default;
        return mouse != null;
    }

    private void Update()
    {
        if (TryReadMousePosition(out Vector2 position)) MousePosition = position;
        HandlePauseInput();
    }

    private void HandlePauseInput()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;
        if (GameManager.Instance != null) GameManager.Instance.TogglePause();
    }

    private void OnMove(InputAction.CallbackContext context) => MoveInput = context.ReadValue<Vector2>().normalized;
    private void OnAttack(InputAction.CallbackContext context) => _attackPressed = context.performed;
    private void OnSprint(InputAction.CallbackContext context) => IsSprintPressed = context.performed;
    private void OnSwap(InputAction.CallbackContext context) => OnSwapPressed?.Invoke();
    private void OnReload(InputAction.CallbackContext context) => OnReloadPressed?.Invoke();
    private void OnDodge(InputAction.CallbackContext context) => OnDodgePressed?.Invoke();
    private void OnInteract(InputAction.CallbackContext context) => OnInteractPressed?.Invoke();
}
