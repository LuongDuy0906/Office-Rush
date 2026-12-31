using UnityEngine;
using UnityEngine.SceneManagement;

public class HomeMenu : MonoBehaviour
{
    private void OnEnable()
    {
        SceneManager.sceneLoaded += HandleSceneLoaded;

        // Also handle the menu being enabled after its scene has loaded.
        if (gameObject.scene.isLoaded)
            HistoryStorage.EnsureToday();
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene == gameObject.scene)
            HistoryStorage.EnsureToday();
    }

    public void Play()
    {
        SceneManager.LoadScene(1);
    }
}
