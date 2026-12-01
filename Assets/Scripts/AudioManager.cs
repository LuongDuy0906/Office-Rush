using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource runSfxSource;
    [SerializeField] private AudioClip jumpSfx;
    [SerializeField] private AudioClip earnedCoinSfx;

    void Start()
    {
        PlayBackgroundMusic();
        runSfxSource.Play();
    }

    private void PlayBackgroundMusic()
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
    public void PlayRunSfx(bool isJump) 
    {
        if(isJump)
        {
            runSfxSource.Pause();
        } else
        {
            runSfxSource.UnPause();
        }
    }
}
