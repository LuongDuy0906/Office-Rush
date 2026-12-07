using UnityEngine;

public class UIManager : MonoBehaviour
{
    private GamePlayUI gamePlayUI;

    void Awake()
    {
        gamePlayUI = GetComponentInChildren<GamePlayUI>();
    }

    void OnEnable()
    {
        GameManager.DistanceChanged += HandleDistanceChanged;
        GameManager.CoinChanged += HandleCoinChanged;
    }

    void OnDisable()
    {
        GameManager.DistanceChanged -= HandleDistanceChanged;
        GameManager.CoinChanged -= HandleCoinChanged;
    }

    private void HandleDistanceChanged(float distance)
    {
        gamePlayUI.ChangeDistanceText(distance);
    }

    private void HandleCoinChanged(int coin)
    {
        gamePlayUI.ChangeCoinText(coin);
    }
}
