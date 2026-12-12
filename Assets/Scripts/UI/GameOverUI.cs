using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI distanceText;
    [SerializeField] private TextMeshProUGUI coinText;

    public void UpdateText(int distance, int coin)
    {
        distanceText.text = distance.ToString();
        coinText.text = coin.ToString();
    }
}
