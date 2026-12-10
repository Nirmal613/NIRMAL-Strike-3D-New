
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Range(0f, 1f)]
    public float masterVolume = 0.8f;

    [Range(0f, 1f)]
    public float musicVolume = 0.7f;

    public bool soundEnabled = true;
    public bool musicEnabled = true;

    private AudioSource source;
    private AudioSource musicSource;

    private AudioClip gunSound;
    private AudioClip hitSound;
    private AudioClip killSound;
    private AudioClip reloadSound;
    private AudioClip backgroundMusic;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        source = gameObject.AddComponent<AudioSource>();
        musicSource = gameObject.AddComponent<AudioSource>();

        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0f;

        musicSource.playOnAwake = false;
        musicSource.loop = true;
        musicSource.spatialBlend = 0f;

        gunSound = CreateSound(90f, 0.16f, 0.8f, true);
        hitSound = CreateSound(650f, 0.10f, 0.5f, false);
        killSound = CreateSound(300f, 0.25f, 0.7f, false);
        reloadSound = CreateSound(1100f, 0.12f, 0.4f, true);

        backgroundMusic = CreateBackgroundMusic();

        musicSource.clip = backgroundMusic;
        UpdateMusic();
    }

    AudioClip CreateSound(
        float frequency,
        float duration,
        float volume,
        bool noise)
    {
        int sampleRate = 44100;
        int count = Mathf.CeilToInt(sampleRate * duration);
        float[] samples = new float[count];

        for (int i = 0; i < count; i++)
        {
            float t = (float)i / sampleRate;
            float envelope = 1f - (float)i / count;

            float wave = Mathf.Sin(
                2f * Mathf.PI * frequency * t);

            if (noise)
            {
                wave = wave * 0.35f +
                    Random.Range(-1f, 1f) * 0.65f;
            }

            samples[i] = wave * envelope * volume;
        }

        AudioClip clip = AudioClip.Create(
            "GameSound", count, 1, sampleRate, false);

        clip.SetData(samples, 0);
        return clip;
    }

    AudioClip CreateBackgroundMusic()
    {
        int sampleRate = 22050;
        int seconds = 8;
        int count = sampleRate * seconds;

        float[] samples = new float[count];

        float[] notes = { 110f, 130.81f, 146.83f, 130.81f };

        for (int i = 0; i < count; i++)
        {
            float time = (float)i / sampleRate;
            int noteIndex = Mathf.FloorToInt(time / 2f) % notes.Length;

            float frequency = notes[noteIndex];

            float wave =
                Mathf.Sin(2f * Mathf.PI * frequency * time) * 0.55f +
                Mathf.Sin(2f * Mathf.PI * frequency * 2f * time) * 0.15f;

            samples[i] = wave * 0.10f;
        }

        AudioClip clip = AudioClip.Create(
            "BackgroundMusic", count, 1, sampleRate, false);

        clip.SetData(samples, 0);
        return clip;
    }

    void PlaySound(AudioClip clip)
    {
        if (!soundEnabled || source == null || clip == null)
            return;

        source.PlayOneShot(clip, masterVolume);
    }

    void UpdateMusic()
    {
        if (musicSource == null)
            return;

        musicSource.volume = musicVolume;

        if (musicEnabled && musicVolume > 0f)
        {
            if (!musicSource.isPlaying)
                musicSource.Play();
        }
        else
        {
            musicSource.Stop();
        }
    }

    public void PlayGun()
    {
        PlaySound(gunSound);
    }

    public void PlayHit()
    {
        PlaySound(hitSound);
    }

    public void PlayKill()
    {
        PlaySound(killSound);
    }

    public void PlayReload()
    {
        PlaySound(reloadSound);
    }

    public void SetVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
    }

    public void SetSoundEnabled(bool enabled)
    {
        soundEnabled = enabled;

        if (!soundEnabled && source != null)
            source.Stop();
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        UpdateMusic();
    }

    public void SetMusicEnabled(bool enabled)
    {
        musicEnabled = enabled;
        UpdateMusic();
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
