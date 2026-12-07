using TMPro;
using UnityEngine;

public class GamePlayUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI distanceText;
    [SerializeField] private TextMeshProUGUI coinText;
    
    public void ChangeDistanceText(float distance)
    {
        distanceText.text = $"{Mathf.FloorToInt(distance)} m";
    }
}
