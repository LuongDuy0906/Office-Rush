using UnityEngine;

public class GameManager : MonoBehaviour
{
    private float runWaySpeed = 6f;
    private int coinEarned = 0;
    private float distanceTraveled = 0;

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
}
