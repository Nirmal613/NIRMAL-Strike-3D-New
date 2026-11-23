
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    private AudioSource source;

    private AudioClip gunSound;
    private AudioClip hitSound;
    private AudioClip killSound;
    private AudioClip reloadSound;

    void Awake()
    {
        Instance = this;

        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;

        gunSound = CreateSound(90f, 0.16f, 0.8f, true);
        hitSound = CreateSound(650f, 0.10f, 0.5f, false);
        killSound = CreateSound(300f, 0.25f, 0.7f, false);
        reloadSound = CreateSound(1100f, 0.12f, 0.4f, true);
    }

    AudioClip CreateSound(float frequency, float duration,
        float volume, bool noise)
    {
        int sampleRate = 44100;
        int count = Mathf.CeilToInt(sampleRate * duration);

        float[] samples = new float[count];

        for (int i = 0; i < count; i++)
        {
            float t = (float)i / sampleRate;
            float envelope = 1f - (float)i / count;

            float wave = Mathf.Sin(2f * Mathf.PI * frequency * t);

            if (noise)
                wave = wave * 0.35f +
                    Random.Range(-1f, 1f) * 0.65f;

            samples[i] = wave * envelope * volume;
        }

        AudioClip clip = AudioClip.Create(
            "GameSound", count, 1, sampleRate, false
        );

        clip.SetData(samples, 0);
        return clip;
    }

    public void PlayGun()
    {
        source.PlayOneShot(gunSound);
    }

    public void PlayHit()
    {
        source.PlayOneShot(hitSound);
    }

    public void PlayKill()
    {
        source.PlayOneShot(killSound);
    }

    public void PlayReload()
    {
        source.PlayOneShot(reloadSound);
    }
}
