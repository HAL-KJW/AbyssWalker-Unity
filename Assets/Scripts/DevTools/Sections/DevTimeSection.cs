#if UNITY_EDITOR || DEBUG
using UnityEngine;

/// <summary>게임 속도와 일시정지</summary>
public sealed class DevTimeSection : DevSection
{
    protected override void Build()
    {
        GameManager game = GameManager.Instance;
        Add("일시정지", game.TogglePause, () => game.CurrentState == GameState.Paused, () => IsPlayable);
        foreach (float speed in Data.gameSpeeds)
            Add($"{speed:0.##}배", () => game.SetGameSpeed(speed), () => Mathf.Approximately(game.GameSpeed, speed));
    }
}
#endif
