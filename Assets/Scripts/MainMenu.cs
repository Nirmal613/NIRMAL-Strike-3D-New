
using UnityEngine;

public class MainMenu : MonoBehaviour
{
    private bool menuOpen = true;
    private bool settingsOpen;
    private bool missionSelectOpen;

    private int selectedMission;
    private Vector2 scrollPosition;

    private GUIStyle titleStyle;
    private GUIStyle headingStyle;
    private GUIStyle infoStyle;
    private GUIStyle buttonStyle;

    void Start()
    {
        Time.timeScale = 0f;

        if (MissionManager.Instance != null)
            selectedMission = MissionManager.Instance.currentMission;
    }

    void SetupStyles()
    {
        if (titleStyle != null)
            return;

        titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.fontSize = Mathf.Clamp(Screen.height / 22, 24, 42);
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.alignment = TextAnchor.MiddleCenter;
        titleStyle.normal.textColor = Color.yellow;

        headingStyle = new GUIStyle(GUI.skin.label);
        headingStyle.fontSize = 22;
        headingStyle.fontStyle = FontStyle.Bold;
        headingStyle.alignment = TextAnchor.MiddleCenter;
        headingStyle.normal.textColor = Color.white;

        infoStyle = new GUIStyle(GUI.skin.label);
        infoStyle.fontSize = 16;
        infoStyle.alignment = TextAnchor.MiddleCenter;
        infoStyle.normal.textColor = Color.white;

        buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 19;
        buttonStyle.fontStyle = FontStyle.Bold;
    }

    void OnGUI()
    {
        if (!menuOpen)
            return;

        SetupStyles();

        float w = Screen.width;
        float h = Screen.height;

        GUI.Box(new Rect(0, 0, w, h), "");

        GUI.Label(
            new Rect(10, h * 0.07f, w - 20, 65),
            "NIRMAL STRIKE 3D",
            titleStyle
        );

        if (settingsOpen)
        {
            DrawSettings(w, h);
            return;
        }

        if (missionSelectOpen)
        {
            DrawMissionSelection(w, h);
            return;
        }

        DrawMainMenu(w, h);
    }

    void DrawMainMenu(float w, float h)
    {
        float bw = Mathf.Min(280f, w - 50f);
        float bh = 55f;
        float x = (w - bw) / 2f;
        float y = h * 0.32f;

        if (GUI.Button(new Rect(x, y, bw, bh), "PLAY", buttonStyle))
            StartSelectedMission();

        if (GUI.Button(new Rect(x, y + 70, bw, bh), "MISSIONS", buttonStyle))
            missionSelectOpen = true;

        if (GUI.Button(new Rect(x, y + 140, bw, bh), "SETTINGS", buttonStyle))
            settingsOpen = true;

        if (GUI.Button(new Rect(x, y + 210, bw, bh), "EXIT", buttonStyle))
            Application.Quit();

        MissionManager manager = MissionManager.Instance;

        if (manager != null)
        {
            GUI.Label(
                new Rect(10, h - 55, w - 20, 30),
                "UNLOCKED MISSIONS: " +
                manager.unlockedMission + "/" +
                manager.missions.Length,
                infoStyle
            );
        }
    }

    void DrawSettings(float w, float h)
    {
        GameSettings s = GameSettings.Instance;

        GUI.Box(
            new Rect(10, 100, w - 20, h - 120),
            "GAME SETTINGS"
        );

        if (s == null)
        {
            GUI.Label(
                new Rect(20, 150, w - 40, 40),
                "SETTINGS SYSTEM NOT FOUND",
                headingStyle
            );
            return;
        }

        float x = 30;
        float width = w - 60;
        float y = 145;

        GUI.Label(new Rect(x, y, width, 30), "MUSIC", infoStyle);
        y += 30;

        s.musicVolume = GUI.HorizontalSlider(
            new Rect(x + 20, y, width - 40, 25),
            s.musicVolume, 0f, 1f
        );

        y += 35;

        s.musicEnabled = GUI.Toggle(
            new Rect(x + 20, y, width - 40, 30),
            s.musicEnabled, "Music Enabled"
        );

        y += 40;

        GUI.Label(new Rect(x, y, width, 30), "SOUND EFFECTS", infoStyle);
        y += 30;

        s.soundVolume = GUI.HorizontalSlider(
            new Rect(x + 20, y, width - 40, 25),
            s.soundVolume, 0f, 1f
        );

        y += 35;

        s.soundEnabled = GUI.Toggle(
            new Rect(x + 20, y, width - 40, 30),
            s.soundEnabled, "Sound Enabled"
        );

        y += 40;

        GUI.Label(new Rect(x, y, width, 30), "AIM SENSITIVITY", infoStyle);
        y += 30;

        s.aimSensitivity = GUI.HorizontalSlider(
            new Rect(x + 20, y, width - 40, 25),
            s.aimSensitivity, 0.01f, 1f
        );

        y += 40;

        GUI.Label(new Rect(x, y, width, 30), "GRAPHICS QUALITY", infoStyle);
        y += 35;

        string[] qualityNames = { "LOW", "MEDIUM", "HIGH" };

        for (int i = 0; i < qualityNames.Length; i++)
        {
            float buttonWidth = (width - 20) / 3f;

            if (GUI.Button(
                new Rect(x + i * (buttonWidth + 10), y, buttonWidth, 45),
                qualityNames[i]))
            {
                s.graphicsQuality = Mathf.Clamp(
                    i, 0, Mathf.Max(0, QualitySettings.names.Length - 1)
                );
            }
        }

        y += 55;

        s.vibrationEnabled = GUI.Toggle(
            new Rect(x + 20, y, width - 40, 30),
            s.vibrationEnabled, "Vibration Enabled"
        );

        y += 45;

        if (GUI.Button(
            new Rect(x + 10, y, width / 2 - 15, 50),
            "RESTORE DEFAULTS"))
        {
            s.RestoreDefaults();
        }

        if (GUI.Button(
            new Rect(x + width / 2 + 5, y, width / 2 - 15, 50),
            "SAVE SETTINGS"))
        {
            s.ApplySettings();
            s.SaveSettings();
        }

        if (GUI.Button(
            new Rect(w / 2 - 100, h - 65, 200, 50),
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

    void DrawMissionSelection(float w, float h)
    {
        MissionManager manager = MissionManager.Instance;

        if (manager == null || manager.missions == null ||
            manager.missions.Length == 0)
        {
            GUI.Label(
                new Rect(10, 120, w - 20, 50),
                "MISSION MANAGER NOT FOUND",
                headingStyle
            );
            DrawBackButton(w, h);
            return;
        }

        selectedMission = Mathf.Clamp(
            selectedMission, 0, manager.missions.Length - 1
        );

        GUI.Label(
            new Rect(10, 70, w - 20, 45),
            "SELECT YOUR MISSION",
            headingStyle
        );

        float top = 125;
        float listHeight = Mathf.Max(100, h - 260);
        float rowHeight = 85;

        scrollPosition = GUI.BeginScrollView(
            new Rect(15, top, w - 30, listHeight),
            scrollPosition,
            new Rect(0, 0, w - 65, manager.missions.Length * rowHeight)
        );

        for (int i = 0; i < manager.missions.Length; i++)
        {
            MissionManager.Mission mission = manager.missions[i];
            bool unlocked = i < manager.unlockedMission;

            GUI.enabled = unlocked;

            string label =
                "MISSION " + (i + 1) +
                "\n" + mission.missionName +
                "\nKILLS: " + mission.targetKills +
                " | REWARD: " + mission.reward;

            if (GUI.Button(
                new Rect(0, i * rowHeight, w - 70, 75),
                label))
            {
                selectedMission = i;
            }
        }

        GUI.enabled = true;
        GUI.EndScrollView();

        if (GUI.Button(
            new Rect(w / 2 - 110, h - 75, 220, 55),
            "START MISSION"))
        {
            StartSelectedMission();
        }

        if (GUI.Button(
            new Rect(15, h - 75, 90, 55),
            "BACK"))
        {
            missionSelectOpen = false;
        }
    }

    void DrawBackButton(float w, float h)
    {
        if (GUI.Button(
            new Rect(w / 2 - 100, h - 80, 200, 50),
            "BACK"))
        {
            missionSelectOpen = false;
        }
    }

    void StartSelectedMission()
    {
        MissionManager manager = MissionManager.Instance;

        if (manager == null)
            return;

        if (selectedMission >= manager.unlockedMission)
            return;

        manager.LoadMission(selectedMission);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.totalKills = 0;
            GameManager.Instance.gameEnded = false;
            GameManager.Instance.missionWon = false;
        }

        menuOpen = false;
        settingsOpen = false;
        missionSelectOpen = false;

        Time.timeScale = 1f;
    }
}
