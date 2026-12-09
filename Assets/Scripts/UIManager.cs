using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject pausePanelUI;
    private GamePlayUI gamePlayUI;

    void Awake()
    {
        gamePlayUI = GetComponentInChildren<GamePlayUI>();
        gamePlayUI.gameObject.SetActive(true);
        pausePanelUI.SetActive(false);
    }

    void OnEnable()
    {
        GameManager.DistanceChanged += HandleDistanceChanged;
        GameManager.CoinChanged += HandleCoinChanged;
        GamePlayUI.PauseGame += HandlePauseGame;
    }

    void OnDisable()
    {
        GameManager.DistanceChanged -= HandleDistanceChanged;
        GameManager.CoinChanged -= HandleCoinChanged;
        GamePlayUI.PauseGame -= HandlePauseGame;
    }

    private void HandleDistanceChanged(float distance)
    {
        gamePlayUI.ChangeDistanceText(distance);
    }

    private void HandleCoinChanged(int coin)
    {
        gamePlayUI.ChangeCoinText(coin);
    }

    private void HandlePauseGame()
    {
        pausePanelUI.SetActive(true);
    }
}
