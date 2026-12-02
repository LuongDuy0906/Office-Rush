using System;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip jumpSfx;
    [SerializeField] private AudioClip earnedCoinSfx;
    [SerializeField] private AudioClip moveSfx;

    void OnEnable()
    {
        PlayerCollision.GameOver += HandleGameOver;
    }

    void OnDisable()
    {
        PlayerCollision.GameOver -= HandleGameOver;
    }

    void Start()
    {
        PlayBackgroundMusic();
    }

    public void PlayBackgroundMusic()
    {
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

    public void PauseBackgroundMusic()
    {
        musicSource.Pause();
    }

    private void HandleGameOver()
    {
        PauseBackgroundMusic();
    }
}
