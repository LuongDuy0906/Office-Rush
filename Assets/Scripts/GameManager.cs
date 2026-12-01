using UnityEngine;

public class GameManager : MonoBehaviour
{
    private float runWaySpeed = 6f;
    private int coinEarned = 0;
    private float distanceTraveled = 0;
    private float initialSpeed;
    public float CurrentSpeed => runWaySpeed;
    public float InitialSpeed => initialSpeed;

    void Start()
    {
        initialSpeed = runWaySpeed;
    }

    void Update()
    {
        //UpdateSpeed();
    }

    public void UpdateCoin(int earned)
    {
        coinEarned += earned;
        Debug.Log(coinEarned);
    }

    public float GetDistance()
    {   
        float step = runWaySpeed * Time.deltaTime;
        distanceTraveled += step;
        Debug.Log(distanceTraveled);
        return step;
    }

    public void UpdateSpeed()
    {
        int stage = Mathf.FloorToInt(distanceTraveled / 100f);
        float targetSpeed = Mathf.Min(24f, 6f + stage * 0.5f);
        runWaySpeed = Mathf.MoveTowards(
            runWaySpeed, targetSpeed, 1f * Time.deltaTime);
    }
}
