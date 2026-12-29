using System;
using UnityEngine;

public enum GameState
{
    Play,
    Pause,
    GameOver
}

public class GameManager : MonoBehaviour
{
    public static event Action<float> DistanceChanged;
    public static event Action<int> CoinChanged;
    public static event Action SpeedUpdated;

    private float runWaySpeed = 6f;
    private int coinEarned = 0;
    private float distanceTraveled = 0;
    private float initialSpeed;
    public float CurrentSpeed => runWaySpeed;
    public float InitialSpeed => initialSpeed;
    private float lastSpeedUpdated;
    private GameState currentGameState = GameState.Play;

    public GameState CurrentGameState => currentGameState;

    void Awake()
    {
        Application.targetFrameRate = 60;
        initialSpeed = runWaySpeed;
        lastSpeedUpdated = runWaySpeed;
    }

    void OnEnable()
    {
        PlayerCollision.GameOver += HandleGameOver;
        GamePlayUI.PauseGame += HandlePauseGameAndResumeGame;
        PausePanelUI.ResumeGame += HandlePauseGameAndResumeGame;
    }

    void OnDisable()
    {
        PlayerCollision.GameOver -= HandleGameOver;
        GamePlayUI.PauseGame -= HandlePauseGameAndResumeGame;
        PausePanelUI.ResumeGame -= HandlePauseGameAndResumeGame;
    }

    void Update()
    {
        UpdateSpeed();
    }

    public void UpdateCoin(int earned)
    {
        coinEarned += earned;
        CoinChanged?.Invoke(coinEarned);
    }

    public float GetDistance()
    {
        float step = runWaySpeed * Time.deltaTime;
        distanceTraveled += step;
        DistanceChanged?.Invoke(distanceTraveled);
        return step;
    }

    public void UpdateSpeed()
    {
        if (currentGameState != GameState.Play) return;
        int stage = Mathf.FloorToInt(distanceTraveled / 100f);
        float targetSpeed = Mathf.Min(24f, 6f + stage * 0.5f);
        runWaySpeed = Mathf.MoveTowards(
            runWaySpeed, targetSpeed, 1f * Time.deltaTime);
        if (targetSpeed > lastSpeedUpdated)
        {
            lastSpeedUpdated = targetSpeed;
            SpeedUpdated?.Invoke();
        }
    }

    public void GameOver()
    {
        SetTimeScale(0);
        currentGameState = GameState.GameOver;
    }

    private void HandlePauseGameAndResumeGame()
    {
        IsGamePause();
    }

    private void IsGamePause()
    {
        if (currentGameState == GameState.GameOver) return;

        if (currentGameState == GameState.Pause)
        {
            currentGameState = GameState.Play;
            SetTimeScale(1);
        }
        else
        {
            currentGameState = GameState.Pause;
            SetTimeScale(0);
        }
    }

    private void SetTimeScale(int timeScale)
    {
        Time.timeScale = timeScale;
    }

    private void HandleGameOver()
    {
        GameOver();
    }
}
