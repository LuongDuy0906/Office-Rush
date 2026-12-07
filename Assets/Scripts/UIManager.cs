using UnityEngine;

public class UIManager : MonoBehaviour
{
    private GamePlayUI gamePlayUI;

    void OnEnable()
    {
        GameManager.DistanceChanged += HandleDistanceChanged;
    }

    void OnDisable()
    {
        GameManager.DistanceChanged -= HandleDistanceChanged;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gamePlayUI = GetComponentInChildren<GamePlayUI>();
    }

    private void HandleDistanceChanged(float distance)
    {
        gamePlayUI.ChangeDistanceText(distance);
    }
}
