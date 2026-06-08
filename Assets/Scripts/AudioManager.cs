using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource effectAudioSource;
    [SerializeField] private AudioSource defaultAudioSource;
    // [SerializeField] private AudioSource bossAudioSource;
    [SerializeField] private AudioClip shootClip;
    [SerializeField] private AudioClip reloadClip;
    [SerializeField] private AudioClip coinClip;

    public void PlayShootSound()
    {
        effectAudioSource.PlayOneShot(shootClip);
    }

    public void PlayReloadSound()
    {
        effectAudioSource.PlayOneShot(reloadClip);
    }


    public void PlayCoinSound()
    {
        effectAudioSource.PlayOneShot(coinClip);
    }

    public void PlayDefaultAudio()
    {
        // bossAudioSource.Stop();
        defaultAudioSource.Play();
        
    }
    
    // public void PlayBossAudio()
    // {
    //     defaultAudioSource.Stop();
    //     bossAudioSource.Play();

    // }

    public void StopAudioGame()
    {
        defaultAudioSource.Stop();
        // bossAudioSource.Stop();
    }
}
