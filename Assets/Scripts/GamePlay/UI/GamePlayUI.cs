using System;
using TMPro;
using UnityEngine;

public class GamePlayUI : MonoBehaviour
{
    public static event Action PauseGame;

    [SerializeField] private TextMeshProUGUI distanceText;
    [SerializeField] private TextMeshProUGUI coinText;

    public void ChangeDistanceText(float distance)
    {
        distanceText.text = $"{Mathf.FloorToInt(distance)}";
    }

    public void ChangeCoinText(int coin)
    {
        coinText.text = coin.ToString();
    }

    public void DoPauseGame()
    {
        PauseGame?.Invoke();
    }
}
