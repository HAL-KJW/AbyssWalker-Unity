using System;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 게임 전체 상태를 관리하는 클래스
/// </summary>
public class GameManager : MonoBehaviour
{
    private static GameManager _instance; 
    public static GameManager Instance
    { get { return _instance; } } // 싱글톤 패턴

    public GameState CurrentState { get; private set; } = GameState.Playing;

    public bool IsPaused // 게임이 일시정지 상태인지 확인
    {
        get
        {
            return CurrentState == GameState.Paused
                || CurrentState == GameState.LevelUp
                || CurrentState == GameState.GameOver;
        }
    }

    public event Action<GameState> OnStateChanged; // 게임 상태 변경 이벤트
    public event Action OnGameOver; // 게임 오버 이벤트

    private void Awake()
    {
        if (_instance != null && _instance != this) // 이미 인스턴스가 존재하면 자신을 파괴
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        Time.timeScale = 1f; // 게임 시작 시 시간 스케일을 1로 설정
        CurrentState = GameState.Playing;
    }

    public void SetState(GameState newState)
    {
        if (CurrentState == newState) return; 

        CurrentState = newState;
        ApplyTimeScale(newState);             // 게임 상태에 따라 시간 스케일 적용

        OnStateChanged?.Invoke(CurrentState); // 상태 변경 이벤트 호출

        if(CurrentState == GameState.GameOver)
        {
            OnGameOver?.Invoke();             // 게임 오버 이벤트 호출
        }
    }

    private void ApplyTimeScale(GameState state)
    {
        if (state == GameState.Playing)
        {
            Time.timeScale = 1f;
        }
        else
        {
            Time.timeScale = 0f;
        }
    }

    public void PauseGame()
    {
        if (CurrentState != GameState.Playing) return; 
        SetState(GameState.Paused);
    }

    public void ResumeGame()
    {
        if (CurrentState != GameState.Paused && CurrentState != GameState.LevelUp) return;
        SetState(GameState.Playing);
    }

    public void TogglePause() 
    {
        if(CurrentState == GameState.Playing)
        {
            PauseGame();
        }
        else if (CurrentState == GameState.Paused)
        {
            ResumeGame();
        }
    }

    public void ReStartGame()
    {
        Time.timeScale = 1f;
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex); 
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();
    }
}