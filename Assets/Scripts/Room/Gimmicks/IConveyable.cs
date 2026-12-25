using UnityEngine;

/// <summary>
/// 컨베이어처럼 바닥이 실어 나를 수 있는 대상
/// </summary>
public interface IConveyable
{
    /// <summary>위에 있는 동안 물리 프레임마다 벨트마다 한 번씩 호출한다.</summary>
    void Carry(Vector3 velocity);
}
