using UnityEngine;

/// <summary>
/// 플레이어의 각 시스템을 연결·조율하는 허브
/// 입력을 받아 이동·회전·무기에 전달
/// </summary>
[RequireComponent(typeof(InputReader))]
[RequireComponent(typeof(PlayerMover))]
[RequireComponent(typeof(PlayerRotator))]
[RequireComponent(typeof(WeaponSystem))]
public class PlayerController : MonoBehaviour
{
    private InputReader _inputReader;
    private PlayerMover _playerMover;
    private PlayerRotator _playerRotator;
    private WeaponSystem _weaponSystem;

    private static bool IsPaused => GameManager.Instance != null && GameManager.Instance.IsPaused;

    private void Awake()
    {
        _inputReader = GetComponent<InputReader>();
        _playerMover = GetComponent<PlayerMover>();
        _playerRotator = GetComponent<PlayerRotator>();
        _weaponSystem = GetComponent<WeaponSystem>();
    }

    private void OnEnable()
    {
        _inputReader.OnSwapPressed += HandleSwap;
        _inputReader.OnReloadPressed += HandleReload;
    }

    private void OnDisable()
    {
        _inputReader.OnSwapPressed -= HandleSwap;
        _inputReader.OnReloadPressed -= HandleReload;
    }

    private void Update()
    {
        if (IsPaused) return;

        _playerRotator.RotateTowardsMouse(_inputReader.MousePosition);
        _weaponSystem.TryAttack(_inputReader.IsAttackPressed);
    }

    private void FixedUpdate()
    {
        // 물리 이동은 FixedUpdate에서 처리
        _playerMover.Move(_inputReader.MoveInput);
    }

    private void HandleSwap()
    {
        if (!IsPaused) _weaponSystem.TrySwap();
    }

    private void HandleReload()
    {
        if (!IsPaused) _weaponSystem.TryReload();
    }
}
