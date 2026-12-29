using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance {private set; get;}

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip mainMenuBackgroundMusic;
    [SerializeField] private AudioClip gamePlayBackgroundMusic;
    [SerializeField] private AudioClip jumpSfx;
    [SerializeField] private AudioClip earnedCoinSfx;
    [SerializeField] private AudioClip moveSfx;
    [SerializeField] private AudioClip gameOverSfx;

    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
        } else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
    }

    public void PlayBackgroundMusic(Scene scene)
    {
        if(scene.buildIndex == 0)
        {
            musicSource.clip = mainMenuBackgroundMusic;
        } else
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

    
    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayBackgroundMusic(scene);
    }
}
