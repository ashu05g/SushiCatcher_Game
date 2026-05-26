using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("SFX Clips")]
    public AudioClip throwWhoosh;
    public AudioClip sushiHit;
    public AudioClip sushiMiss;

    [Header("Combo Voice Lines")]
    public AudioClip comboDouble;
    public AudioClip comboTriple;
    public AudioClip comboQuad;
    public AudioClip comboAmazing;

    [Header("Music")]
    public AudioClip backgroundMusic;

    [Header("Volume")]
    [Range(0f, 1f)] public float sfxVolume = 0.8f;
    [Range(0f, 1f)] public float musicVolume = 0.4f;
    [Range(0f, 1f)] public float voiceVolume = 0.9f;

    private AudioSource sfxSource;
    private AudioSource musicSource;
    private AudioSource voiceSource;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        // Keep audio alive across scene loads
        DontDestroyOnLoad(gameObject);

        // Create 3 separate audio sources for layering
        sfxSource = gameObject.AddComponent<AudioSource>();
        musicSource = gameObject.AddComponent<AudioSource>();
        voiceSource = gameObject.AddComponent<AudioSource>();

        // Music loops forever
        musicSource.loop = true;
        musicSource.volume = musicVolume;
        musicSource.clip = backgroundMusic;
        musicSource.Play();
    }

    public void PlayThrow()
    {
        if (throwWhoosh != null)
            sfxSource.PlayOneShot(throwWhoosh, sfxVolume);
    }

    public void PlayHit()
    {
        if (sushiHit != null)
            sfxSource.PlayOneShot(sushiHit, sfxVolume);
    }

    public void PlayMiss()
    {
        if (sushiMiss != null)
            sfxSource.PlayOneShot(sushiMiss, sfxVolume * 0.7f);
    }

    public void PlayComboVoice(int comboCount)
    {
        AudioClip clip = null;

        switch (comboCount)
        {
            case 2: clip = comboDouble; break;
            case 3: clip = comboTriple; break;
            case 4: clip = comboQuad; break;
            default:
                if (comboCount >= 5) clip = comboAmazing;
                break;
        }

        if (clip != null)
        {
            voiceSource.Stop(); // cut previous voice line
            voiceSource.PlayOneShot(clip, voiceVolume);
        }
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

    public void SetMusicVolume(float vol)
    {
        musicVolume = vol;
        musicSource.volume = vol;
    }
}