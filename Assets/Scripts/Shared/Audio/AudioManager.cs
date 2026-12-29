using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-100)]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource uiSource;
    [SerializeField] private AudioClip mainMenuBackgroundMusic;
    [SerializeField] private AudioClip gamePlayBackgroundMusic;
    [SerializeField] private AudioClip jumpSfx;
    [SerializeField] private AudioClip earnedCoinSfx;
    [SerializeField] private AudioClip moveSfx;
    [SerializeField] private AudioClip gameOverSfx;
    [SerializeField] private AudioClip buttonSfx;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        if (uiSource == null) uiSource = gameObject.AddComponent<AudioSource>();
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void PlayBackgroundMusic(Scene scene)
    {
        if (scene.buildIndex == 0)
        {
            musicSource.clip = mainMenuBackgroundMusic;
        }
        else
        {
            musicSource.clip = gamePlayBackgroundMusic;
        }
        musicSource.Play();
    }

    private void PlaySfx(AudioClip clip, bool isLoop)
    {
        sfxSource.clip = clip;
        sfxSource.loop = isLoop;
        sfxSource.Play();
    }

    public void PlayJumpSfx() => PlaySfx(jumpSfx, false);
    public void PlayEarnedCoinSfx() => PlaySfx(earnedCoinSfx, false);
    public void PlayMoveSfx() => PlaySfx(moveSfx, false);
    public void PlayGameOverSfx() => PlaySfx(gameOverSfx, false);

    public void PlayButtonSfx()
    {
        if (buttonSfx != null) uiSource.PlayOneShot(buttonSfx);
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayBackgroundMusic(scene);
    }
}
