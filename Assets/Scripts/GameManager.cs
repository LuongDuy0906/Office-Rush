using System;
using UnityEngine;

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
    private bool isGameOver;
    public bool IsGameOver => isGameOver;
    private float lastSpeedUpdated;

    void Awake()
    {
        initialSpeed = runWaySpeed;
        lastSpeedUpdated = runWaySpeed;
        isGameOver = false;
    }

    void OnEnable()
    {
        PlayerCollision.GameOver += HandleGameOver;
    }

    void OnDisable()
    {
        PlayerCollision.GameOver -= HandleGameOver;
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
        int stage = Mathf.FloorToInt(distanceTraveled / 100f);
        float targetSpeed = Mathf.Min(24f, 6f + stage * 0.5f);
        runWaySpeed = Mathf.MoveTowards(
            runWaySpeed, targetSpeed, 1f * Time.deltaTime);
        if(targetSpeed > lastSpeedUpdated)
        {
            lastSpeedUpdated = targetSpeed;
            SpeedUpdated?.Invoke();
        }
    }

    public void GameOver()
    {
        SetTimeScale(0);
        isGameOver = true;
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
