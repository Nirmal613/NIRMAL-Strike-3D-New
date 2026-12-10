using UnityEngine;

public class GameSettings : MonoBehaviour
{
    public static GameSettings Instance;

    [Header("Audio")]
    [Range(0f, 1f)]
    public float musicVolume = 0.7f;

    [Range(0f, 1f)]
    public float soundVolume = 0.8f;

    public bool musicEnabled = true;
    public bool soundEnabled = true;

    [Header("Controls")]
    public bool vibrationEnabled = true;

    [Range(0.01f, 1f)]
    public float aimSensitivity = 0.15f;

    [Header("Graphics")]
    public int graphicsQuality = 2;

    [Header("Music Source")]
    public AudioSource backgroundMusic;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        LoadSettings();
    }

    void Start()
    {
        ApplySettings();
    }

    public void SetMusicVolume(float value)
    {
        musicVolume = Mathf.Clamp01(value);
        ApplySettings();
        SaveSettings();
    }

    public void SetSoundVolume(float value)
    {
        soundVolume = Mathf.Clamp01(value);
        ApplySettings();
        SaveSettings();
    }

    public void SetMusicEnabled(bool value)
    {
        musicEnabled = value;
        ApplySettings();
        SaveSettings();
    }

    public void SetSoundEnabled(bool value)
    {
        soundEnabled = value;
        ApplySettings();
        SaveSettings();
    }

    public void SetVibration(bool value)
    {
        vibrationEnabled = value;
        SaveSettings();
    }

    public void Vibrate()
    {
        if (vibrationEnabled)
            Handheld.Vibrate();
    }

    public void SetAimSensitivity(float value)
    {
        aimSensitivity = Mathf.Clamp(value, 0.01f, 1f);
        ApplySettings();
        SaveSettings();
    }

    public void SetGraphicsQuality(int value)
    {
        graphicsQuality = Mathf.Clamp(
            value, 0, QualitySettings.names.Length - 1
        );

        ApplySettings();
        SaveSettings();
    }

    public void ApplySettings()
    {
        AudioListener.volume = 1f;

        if (backgroundMusic != null)
        {
            backgroundMusic.volume =
                musicEnabled ? musicVolume : 0f;
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetVolume(soundVolume);
            AudioManager.Instance.SetSoundEnabled(soundEnabled);
        }

        if (QualitySettings.names.Length > 0)
        {
            int level = Mathf.Clamp(
                graphicsQuality,
                0,
                QualitySettings.names.Length - 1
            );

            QualitySettings.SetQualityLevel(level, true);
        }

        PlayerMovement[] players =
            FindObjectsOfType<PlayerMovement>();

        foreach (PlayerMovement player in players)
            player.lookSensitivity = aimSensitivity;

        MobileCameraController[] cameras =
            FindObjectsOfType<MobileCameraController>();

        foreach (MobileCameraController camera in cameras)
            camera.sensitivity = aimSensitivity;
    }

    public void SaveSettings()
    {
        PlayerPrefs.SetFloat("MusicVolume", musicVolume);
        PlayerPrefs.SetFloat("SoundVolume", soundVolume);
        PlayerPrefs.SetInt("MusicEnabled", musicEnabled ? 1 : 0);
        PlayerPrefs.SetInt("SoundEnabled", soundEnabled ? 1 : 0);
        PlayerPrefs.SetInt("VibrationEnabled", vibrationEnabled ? 1 : 0);
        PlayerPrefs.SetFloat("AimSensitivity", aimSensitivity);
        PlayerPrefs.SetInt("GraphicsQuality", graphicsQuality);

        PlayerPrefs.Save();
    }

    public void LoadSettings()
    {
        musicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.7f);
        soundVolume = PlayerPrefs.GetFloat("SoundVolume", 0.8f);

        musicEnabled =
            PlayerPrefs.GetInt("MusicEnabled", 1) == 1;

        soundEnabled =
            PlayerPrefs.GetInt("SoundEnabled", 1) == 1;

        vibrationEnabled =
            PlayerPrefs.GetInt("VibrationEnabled", 1) == 1;

        aimSensitivity =
            PlayerPrefs.GetFloat("AimSensitivity", 0.15f);

        graphicsQuality =
            PlayerPrefs.GetInt("GraphicsQuality", 2);

        graphicsQuality = Mathf.Clamp(
            graphicsQuality,
            0,
            Mathf.Max(0, QualitySettings.names.Length - 1)
        );
    }

    public void RestoreDefaults()
    {
        musicVolume = 0.7f;
        soundVolume = 0.8f;
        musicEnabled = true;
        soundEnabled = true;
        vibrationEnabled = true;
        aimSensitivity = 0.15f;
        graphicsQuality = 2;

        ApplySettings();
        SaveSettings();
    }
}
