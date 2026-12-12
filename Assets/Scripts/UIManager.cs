using UnityEngine;

public class UIManager : MonoBehaviour
{
    private GamePlayUI gamePlayUI;
    private PausePanelUI pausePanelUI;
    private GameOverUI gameOverUI;
    private int currentDistance;
    private int currentCoin;

    void Awake()
    {
        gamePlayUI = GetComponentInChildren<GamePlayUI>(true);
        gamePlayUI.gameObject.SetActive(true);
        pausePanelUI = GetComponentInChildren<PausePanelUI>(true);
        pausePanelUI.gameObject.SetActive(false);
        gameOverUI = GetComponentInChildren<GameOverUI>(true);
        gameOverUI.gameObject.SetActive(false);
    }

    void OnEnable()
    {
        GameManager.DistanceChanged += HandleDistanceChanged;
        GameManager.CoinChanged += HandleCoinChanged;
        GamePlayUI.PauseGame += HandlePauseGame;
        PlayerCollision.GameOver += HandleGameOver;
    }

    void OnDisable()
    {
        GameManager.DistanceChanged -= HandleDistanceChanged;
        GameManager.CoinChanged -= HandleCoinChanged;
        GamePlayUI.PauseGame -= HandlePauseGame;
        PlayerCollision.GameOver -= HandleGameOver;
    }

    private void HandleDistanceChanged(float distance)
    {
        gamePlayUI.ChangeDistanceText(distance);
        currentDistance = Mathf.FloorToInt(distance);
    }

    private void HandleCoinChanged(int coin)
    {
        gamePlayUI.ChangeCoinText(coin);
        currentCoin = coin;
    }

    private void HandlePauseGame()
    {
        pausePanelUI.gameObject.SetActive(true);
    }

    private void HandleGameOver()
    {
        gamePlayUI.gameObject.SetActive(false);
        gameOverUI.gameObject.SetActive(true);
        gameOverUI.UpdateText(currentDistance, currentCoin);
    }
}
