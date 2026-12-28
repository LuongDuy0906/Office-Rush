using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI distanceText;
    [SerializeField] private TextMeshProUGUI coinText;

    public void UpdateText(int distance, int coin)
    {
        distanceText.text = distance.ToString();
        coinText.text = coin.ToString();
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene(0);
    }
}
