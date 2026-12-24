using UnityEngine;

/// <summary>
/// 플레이어의 각 시스템을 연결·조율하는 허브
/// 입력을 받아 이동·회전·무기에 전달
/// </summary>
[RequireComponent(typeof(InputReader))]
[RequireComponent(typeof(PlayerMover))]
[RequireComponent(typeof(PlayerRotator))]
[RequireComponent(typeof(WeaponSystem))]
[RequireComponent(typeof(PlayerDodge))]
[RequireComponent(typeof(PlayerSprint))]
public class PlayerController : MonoBehaviour
{
    private InputReader _inputReader;
    private PlayerMover _playerMover;
    private PlayerRotator _playerRotator;
    private WeaponSystem _weaponSystem;
    private PlayerDodge _dodge;
    private PlayerSprint _sprint;
    private Transform _view; // 이동 기준 카메라

    private static bool IsPaused => GameManager.Instance != null && GameManager.Instance.IsPaused;

    private void Awake()
    {
        _inputReader = GetComponent<InputReader>();
        _playerMover = GetComponent<PlayerMover>();
        _playerRotator = GetComponent<PlayerRotator>();
        _weaponSystem = GetComponent<WeaponSystem>();
        _dodge = GetComponent<PlayerDodge>();
        _sprint = GetComponent<PlayerSprint>();
        if (Camera.main != null) _view = Camera.main.transform;
    }

    private void OnEnable()
    {
        _inputReader.OnSwapPressed += HandleSwap;
        _inputReader.OnReloadPressed += HandleReload;
        _inputReader.OnDodgePressed += HandleDodge;
    }

    private void OnDisable()
    {
        _inputReader.OnSwapPressed -= HandleSwap;
        _inputReader.OnReloadPressed -= HandleReload;
        _inputReader.OnDodgePressed -= HandleDodge;
    }

    private void Update()
    {
        if (IsPaused || _dodge.IsDodging) return; // 회피 중에는 조준·공격 불가

        if (_weaponSystem.Melee?.Sequence is { IsActive: true }) return;
        _playerRotator.RotateTowardsMouse(_inputReader.MousePosition);
        _weaponSystem.TryAttack(_inputReader.IsAttackPressed);
    }

    private void FixedUpdate()
    {
        // 물리 이동은 FixedUpdate에서 처리
        if (_dodge.IsDodging) return; // 회피 중 이동은 PlayerDodge가 담당

        Vector3 direction = GetMoveDirection();
        if (_weaponSystem.Melee?.Sequence is { IsActive: true } action)
        {
            _sprint.Tick(false, false, Time.fixedDeltaTime);
            action.Move(direction);
            return;
        }
        float speedMultiplier = _sprint.Tick(_inputReader.IsSprintPressed, direction.sqrMagnitude > 0.01f, Time.fixedDeltaTime);
        _playerMover.Move(direction, speedMultiplier);
    }

    private void HandleSwap()
    {
        if (!IsPaused) _weaponSystem.TrySwap();
    }

    private void HandleDodge()
    {
        if (IsPaused || _weaponSystem.CurrentWeapon == null) return;

        _dodge.TryDodge(GetMoveDirection(), // 입력 없으면 PlayerDodge가 정면 사용
            _weaponSystem.CurrentWeapon.Data.dodgeType);
    }

    /// <summary>
    /// 입력을 화면 기준 월드 방향으로 변환 (W = 화면 위쪽)
    /// </summary>
    private Vector3 GetMoveDirection()
    {
        Vector2 input = _inputReader.MoveInput;
        Vector3 direction = new Vector3(input.x, 0f, input.y);
        if (_view == null) return direction;
        return Quaternion.Euler(0f, _view.eulerAngles.y, 0f) * direction;
    }

    private void HandleReload()
    {
        if (!IsPaused) _weaponSystem.TryReload();
    }
}
