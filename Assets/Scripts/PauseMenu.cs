
using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    private bool isPaused;
    private bool settingsOpen;

    private GUIStyle headingStyle;
    private GUIStyle buttonStyle;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            TogglePause();
    }

    void SetupStyles()
    {
        if (headingStyle != null)
            return;

        headingStyle = new GUIStyle(GUI.skin.label);
        headingStyle.fontSize = 25;
        headingStyle.fontStyle = FontStyle.Bold;
        headingStyle.alignment = TextAnchor.MiddleCenter;
        headingStyle.normal.textColor = Color.white;

        buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 18;
        buttonStyle.fontStyle = FontStyle.Bold;
    }

    void OnGUI()
    {
        SetupStyles();

        float w = Screen.width;
        float h = Screen.height;

        GUI.skin.button.fontSize =
            Mathf.Clamp(Screen.height / 35, 16, 25);

        if (!isPaused)
        {
            if (GUI.Button(
                new Rect(w - 125, 15, 110, 48),
                "PAUSE"))
            {
                PauseGame();
            }

            return;
        }

        GUI.Box(
            new Rect(w / 2 - 165, h / 2 - 210, 330, 420),
            "GAME PAUSED"
        );

        if (settingsOpen)
        {
            DrawPauseSettings(w, h);
            return;
        }

        float x = w / 2 - 115;
        float y = h / 2 - 135;

        if (GUI.Button(new Rect(x, y, 230, 55), "RESUME"))
            ResumeGame();

        if (GUI.Button(new Rect(x, y + 70, 230, 55), "SETTINGS"))
            settingsOpen = true;

        if (GUI.Button(new Rect(x, y + 140, 230, 55), "RESTART"))
        {
            Time.timeScale = 1f;

            if (GameManager.Instance != null)
                GameManager.Instance.RestartScene();
        }

        if (GUI.Button(new Rect(x, y + 210, 230, 55), "EXIT GAME"))
        {
            Time.timeScale = 1f;
            Application.Quit();
        }
    }

    void DrawPauseSettings(float w, float h)
    {
        GameSettings s = GameSettings.Instance;

        if (s == null)
            return;

        float x = w / 2 - 130;
        float width = 260;
        float y = h / 2 - 155;

        GUI.Label(new Rect(x, y, width, 30), "MUSIC VOLUME");
        y += 30;

        s.musicVolume = GUI.HorizontalSlider(
            new Rect(x, y, width, 25),
            s.musicVolume, 0f, 1f
        );

        y += 40;

        GUI.Label(new Rect(x, y, width, 30), "SOUND VOLUME");
        y += 30;

        s.soundVolume = GUI.HorizontalSlider(
            new Rect(x, y, width, 25),
            s.soundVolume, 0f, 1f
        );

        y += 40;

        GUI.Label(new Rect(x, y, width, 30), "AIM SENSITIVITY");
        y += 30;

        s.aimSensitivity = GUI.HorizontalSlider(
            new Rect(x, y, width, 25),
            s.aimSensitivity, 0.01f, 1f
        );

        y += 35;

        s.musicEnabled = GUI.Toggle(
            new Rect(x, y, width, 30),
            s.musicEnabled, "Music Enabled"
        );

        y += 30;

        s.soundEnabled = GUI.Toggle(
            new Rect(x, y, width, 30),
            s.soundEnabled, "Sound Enabled"
        );

        y += 30;

        s.vibrationEnabled = GUI.Toggle(
            new Rect(x, y, width, 30),
            s.vibrationEnabled, "Vibration Enabled"
        );

        if (GUI.Button(
            new Rect(x, h / 2 + 145, width, 45),
            "BACK"))
        {
            s.ApplySettings();
            s.SaveSettings();
            settingsOpen = false;
        }

        if (GUI.changed)
        {
            s.ApplySettings();
            s.SaveSettings();
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        isPaused = false;
        settingsOpen = false;
        Time.timeScale = 1f;
    }

    public void TogglePause()
    {
        if (isPaused)
            ResumeGame();
        else
            PauseGame();
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
