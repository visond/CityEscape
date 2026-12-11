using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public AudioSource musicSource;
    public AudioSource sfxSource;

    public AudioClip backgroundMusic;
    public AudioClip coinSound;
    public AudioClip crashSound;
    public AudioClip buttonSound;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            // get audio sources automatically
            AudioSource[] sources = GetComponents<AudioSource>();
            if (sources.Length >= 2)
            {
                musicSource = sources[0];
                sfxSource = sources[1];
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // load mute state from main menu
        bool isMuted = PlayerPrefs.GetInt("Muted", 0) == 1;
        AudioListener.pause = isMuted;

        // play background music
        if (backgroundMusic != null && musicSource != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.loop = true;
            musicSource.volume = 0.5f;
            musicSource.Play();
        }
    }

    public void PlayCoin()
    {
        if (coinSound != null && sfxSource != null)
            sfxSource.PlayOneShot(coinSound);
    }

    public void PlayCrash()
    {
        if (crashSound != null && sfxSource != null)
            sfxSource.PlayOneShot(crashSound);
    }

    public void PlayButton()
    {
        if (buttonSound != null && sfxSource != null)
            sfxSource.PlayOneShot(buttonSound);
    }

    public void StopMusic()
    {
        if (musicSource != null)
            musicSource.Stop();
    }

    public void SetMute(bool muted)
    {
        AudioListener.pause = muted;
    }
}