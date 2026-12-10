
using UnityEngine;

public class GameSettings : MonoBehaviour
{
    public static GameSettings Instance;

    [Range(0f, 1f)] public float musicVolume = 0.7f;
    [Range(0f, 1f)] public float soundVolume = 0.8f;
    [Range(0.01f, 1f)] public float aimSensitivity = 0.15f;

    public bool musicEnabled = true;
    public bool soundEnabled = true;
    public bool vibrationEnabled = true;

    public int graphicsQuality = 2;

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

    public void ApplySettings()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetVolume(soundVolume);
            AudioManager.Instance.SetSoundEnabled(soundEnabled);
        }

        int maxQuality = Mathf.Max(0, QualitySettings.names.Length - 1);
        graphicsQuality = Mathf.Clamp(graphicsQuality, 0, maxQuality);

        if (QualitySettings.names.Length > 0)
            QualitySettings.SetQualityLevel(graphicsQuality, true);

        PlayerMovement[] players = FindObjectsOfType<PlayerMovement>();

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
        PlayerPrefs.SetFloat("AimSensitivity", aimSensitivity);

        PlayerPrefs.SetInt("MusicEnabled", musicEnabled ? 1 : 0);
        PlayerPrefs.SetInt("SoundEnabled", soundEnabled ? 1 : 0);
        PlayerPrefs.SetInt("VibrationEnabled", vibrationEnabled ? 1 : 0);
        PlayerPrefs.SetInt("GraphicsQuality", graphicsQuality);

        PlayerPrefs.Save();
    }

    public void LoadSettings()
    {
        musicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.7f);
        soundVolume = PlayerPrefs.GetFloat("SoundVolume", 0.8f);
        aimSensitivity = PlayerPrefs.GetFloat("AimSensitivity", 0.15f);

        musicEnabled = PlayerPrefs.GetInt("MusicEnabled", 1) == 1;
        soundEnabled = PlayerPrefs.GetInt("SoundEnabled", 1) == 1;
        vibrationEnabled = PlayerPrefs.GetInt("VibrationEnabled", 1) == 1;

        graphicsQuality = PlayerPrefs.GetInt("GraphicsQuality", 2);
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

    public void SetAimSensitivity(float value)
    {
        aimSensitivity = Mathf.Clamp(value, 0.01f, 1f);
        ApplySettings();
        SaveSettings();
    }

    public void SetGraphicsQuality(int value)
    {
        graphicsQuality = value;
        ApplySettings();
        SaveSettings();
    }

    public void SetMusicEnabled(bool value)
    {
        musicEnabled = value;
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

    public void RestoreDefaults()
    {
        musicVolume = 0.7f;
        soundVolume = 0.8f;
        aimSensitivity = 0.15f;

        musicEnabled = true;
        soundEnabled = true;
        vibrationEnabled = true;

        graphicsQuality = Mathf.Min(2, Mathf.Max(0, QualitySettings.names.Length - 1));

        ApplySettings();
        SaveSettings();
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
