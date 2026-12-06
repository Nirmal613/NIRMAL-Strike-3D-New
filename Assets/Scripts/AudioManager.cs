
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Settings")]
    [Range(0f, 1f)]
    public float masterVolume = 1f;

    public bool soundEnabled = true;

    private AudioSource source;

    private AudioClip gunSound;
    private AudioClip hitSound;
    private AudioClip killSound;
    private AudioClip reloadSound;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        source = GetComponent<AudioSource>();

        if (source == null)
            source = gameObject.AddComponent<AudioSource>();

        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0f;
        source.volume = masterVolume;

        gunSound = CreateSound(90f, 0.16f, 0.8f, true);
        hitSound = CreateSound(650f, 0.10f, 0.5f, false);
        killSound = CreateSound(300f, 0.25f, 0.7f, false);
        reloadSound = CreateSound(1100f, 0.12f, 0.4f, true);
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
                2f * Mathf.PI * frequency * t
            );

            if (noise)
            {
                wave = wave * 0.35f +
                    Random.Range(-1f, 1f) * 0.65f;
            }

            samples[i] = wave * envelope * volume;
        }

        AudioClip clip = AudioClip.Create(
            "GameSound",
            count,
            1,
            sampleRate,
            false
        );

        clip.SetData(samples, 0);

        return clip;
    }

    void PlaySound(AudioClip clip)
    {
        if (!soundEnabled || source == null || clip == null)
            return;

        source.PlayOneShot(clip, Mathf.Clamp01(masterVolume));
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
        if (source != null)
            source.volume = masterVolume;
    }

    public void SetSoundEnabled(bool enabled)
    {
        soundEnabled = enabled;

        if (!soundEnabled && source != null)
            source.Stop();
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
