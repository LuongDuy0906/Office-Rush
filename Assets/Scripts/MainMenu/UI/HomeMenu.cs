using UnityEngine;
using UnityEngine.SceneManagement;

public class HomeMenu : MonoBehaviour
{
    [SerializeField] private AchievementData[] achievements;
    public AchievementData[] Achievements => achievements;

    private void OnEnable()
    {
        SceneManager.sceneLoaded += HandleSceneLoaded;

        // Also handle the menu being enabled after its scene has loaded.
        if (gameObject.scene.isLoaded)
            InitializePlayerData();
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene == gameObject.scene)
            InitializePlayerData();
    }

    private void InitializePlayerData()
    {
        HistoryStorage.EnsureToday();
        AchievementProgressStorage.EnsureInitialized(achievements);
    }

    public void Play()
    {
        SceneManager.LoadScene(1);
    }
}
