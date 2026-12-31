using System;
using System.Globalization;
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
    private string runId;
    private DateTime runStartedAt;

    public GameState CurrentGameState => currentGameState;

    void Awake()
    {
        Application.targetFrameRate = 60;
        initialSpeed = runWaySpeed;
        lastSpeedUpdated = runWaySpeed;
        runId = Guid.NewGuid().ToString("N");
        runStartedAt = DateTime.Now;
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
        if (currentGameState != GameState.Play) return;
        coinEarned += earned;
        CoinChanged?.Invoke(coinEarned);
    }

    public float GetDistance()
    {
        if (currentGameState != GameState.Play) return 0f;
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
        if (currentGameState == GameState.GameOver) return;
        SetTimeScale(0);
        currentGameState = GameState.GameOver;
        SaveRunHistory();
    }

    private void SaveRunHistory()
    {
        var result = new HistoryRun
        {
            runId = runId,
            timePlay = runStartedAt.ToString("HH:mm:ss", CultureInfo.InvariantCulture),
            coin = coinEarned,
            distance = distanceTraveled
        };
        HistoryStorage.AddRun(result, DateTime.Now);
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
