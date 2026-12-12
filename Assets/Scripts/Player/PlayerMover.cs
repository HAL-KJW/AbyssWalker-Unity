using UnityEngine;

/// <summary>
/// 플레이어 이동을 담당하는 클래스
/// 물리 기반 이동(Rigidbody)
/// 월드 좌표 기준 이동
/// </summary>

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(PlayerStats))]
public class PlayerMover : MonoBehaviour
{
    private Rigidbody _rigidbody;
    private PlayerStats _stats;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _stats = GetComponent<PlayerStats>();
        InitializeRigidbody();
    }

    /// <summary>
    /// Rigidbody 설정 초기화
    /// 물리충돌시 캐릭터가 넘어지는것 방지하기위한 회전 고정
    /// </summary>
    private void InitializeRigidbody()
    {
        _rigidbody.freezeRotation = true;
    }

    /// <summary>
    /// 입력 캐릭터 이동
    /// </summary>
    /// <param name="worldDirection">월드 기준 이동 방향 (PlayerController가 카메라 기준으로 변환)</param>
    public void Move(Vector3 worldDirection, float speedMultiplier = 1f)
    {
        ApplyMovement(worldDirection, speedMultiplier);
    }


    /// <summary>
    /// velocity 방식: AddForce보다 반응성이 좋아 액션 게임에 적합합니다
    /// Y축(중력)은 유지하면서 XZ축만 이동에 사용
    /// </summary>
    private void ApplyMovement(Vector3 direction, float speedMultiplier)
    {
        float speed = _stats.RuntimeData.MoveSpeed * speedMultiplier;
        Vector3 velocity = direction * speed;
        _rigidbody.linearVelocity = new Vector3(velocity.x, _rigidbody.linearVelocity.y, velocity.z);
    }
}
