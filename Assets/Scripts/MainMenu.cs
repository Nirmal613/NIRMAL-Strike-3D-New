
using UnityEngine;

public class MainMenu : MonoBehaviour
{
    private bool menuOpen = true;
    private bool settingsOpen = false;
    private bool missionSelectOpen = false;

    private int selectedMission = 0;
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

    void OnGUI()
    {
        if (!menuOpen)
            return;

        float w = Screen.width;
        float h = Screen.height;

        SetupStyles();

        GUI.Box(new Rect(0, 0, w, h), "");

        GUI.Label(
            new Rect(10, h * 0.08f, w - 20, 65),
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

    void SetupStyles()
    {
        if (titleStyle != null)
            return;

        titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.fontSize = 32;
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.alignment = TextAnchor.MiddleCenter;
        titleStyle.normal.textColor = Color.yellow;

        headingStyle = new GUIStyle(GUI.skin.label);
        headingStyle.fontSize = 23;
        headingStyle.fontStyle = FontStyle.Bold;
        headingStyle.alignment = TextAnchor.MiddleCenter;
        headingStyle.normal.textColor = Color.white;

        infoStyle = new GUIStyle(GUI.skin.label);
        infoStyle.fontSize = 17;
        infoStyle.alignment = TextAnchor.MiddleCenter;
        infoStyle.normal.textColor = Color.white;

        buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 19;
        buttonStyle.fontStyle = FontStyle.Bold;
    }

    void DrawMainMenu(float w, float h)
    {
        float buttonWidth = Mathf.Min(280f, w - 50f);
        float buttonHeight = 55f;
        float x = (w - buttonWidth) / 2f;
        float startY = h * 0.34f;

        if (GUI.Button(
            new Rect(x, startY, buttonWidth, buttonHeight),
            "PLAY",
            buttonStyle))
        {
            StartSelectedMission();
        }

        if (GUI.Button(
            new Rect(x, startY + 75f, buttonWidth, buttonHeight),
            "MISSIONS",
            buttonStyle))
        {
            missionSelectOpen = true;
        }

        if (GUI.Button(
            new Rect(x, startY + 150f, buttonWidth, buttonHeight),
            "SETTINGS",
            buttonStyle))
        {
            settingsOpen = true;
        }

        if (GUI.Button(
            new Rect(x, startY + 225f, buttonWidth, buttonHeight),
            "EXIT",
            buttonStyle))
        {
            Application.Quit();
        }

        MissionManager manager = MissionManager.Instance;

        if (manager != null)
        {
            GUI.Label(
                new Rect(10, h - 65, w - 20, 35),
                "UNLOCKED MISSIONS: " +
                manager.unlockedMission + "/" +
                manager.missions.Length,
                infoStyle
            );
        }
    }

    void DrawSettings(float w, float h)
    {
        GUI.Box(
            new Rect(w / 2 - 150, h / 2 - 130, 300, 260),
            "SETTINGS"
        );

        GUI.Label(
            new Rect(w / 2 - 120, h / 2 - 65, 240, 35),
            "NIRMAL STRIKE 3D",
            headingStyle
        );

        GUI.Label(
            new Rect(w / 2 - 120, h / 2 - 25, 240, 35),
            "Version 1.0",
            infoStyle
        );

        if (GUI.Button(
            new Rect(w / 2 - 100, h / 2 + 55, 200, 55),
            "BACK",
            buttonStyle))
        {
            settingsOpen = false;
        }
    }

    void DrawMissionSelection(float w, float h)
    {
        MissionManager manager = MissionManager.Instance;

        if (manager == null ||
            manager.missions == null ||
            manager.missions.Length == 0)
        {
            GUI.Label(
                new Rect(20, 120, w - 40, 50),
                "MISSION MANAGER NOT FOUND!",
                headingStyle
            );

            DrawBackButton(w, h);
            return;
        }

        selectedMission = Mathf.Clamp(
            selectedMission,
            0,
            manager.missions.Length - 1
        );

        GUI.Label(
            new Rect(10, 65, w - 20, 45),
            "SELECT YOUR MISSION",
            headingStyle
        );

        GUI.Label(
            new Rect(10, 105, w - 20, 30),
            "TOTAL REWARDS: " + manager.totalRewards,
            infoStyle
        );

        float listTop = 145f;
        float bottomSpace = 180f;

        float listHeight = Mathf.Max(
            100f,
            h - listTop - bottomSpace
        );

        float rowHeight = 90f;

        scrollPosition = GUI.BeginScrollView(
            new Rect(15, listTop, w - 30, listHeight),
            scrollPosition,
            new Rect(
                0,
                0,
                w - 65,
                manager.missions.Length * rowHeight
            )
        );

        for (int i = 0; i < manager.missions.Length; i++)
        {
            MissionManager.Mission mission =
                manager.missions[i];

            bool unlocked = i < manager.unlockedMission;
            bool isSelected = selectedMission == i;

            string status = unlocked
                ? (isSelected ? "SELECTED" : "UNLOCKED")
                : "LOCKED";

            string text =
                "MISSION " + (i + 1) +
                "\n" + mission.missionName +
                "\nKILLS: " + mission.targetKills +
                " | TIME: " + mission.timeLimit + "s" +
                " | REWARD: " + mission.reward +
                "\n" + status;

            GUI.enabled = unlocked;

            if (GUI.Button(
                new Rect(0, i * rowHeight, w - 70, 78),
                text))
            {
                selectedMission = i;
            }

            GUI.enabled = true;
        }

        GUI.EndScrollView();

        MissionManager.Mission selected =
            manager.missions[selectedMission];

        GUI.Label(
            new Rect(10, h - 145, w - 20, 30),
            "SELECTED: " + selected.missionName,
            headingStyle
        );

        GUI.Label(
            new Rect(10, h - 115, w - 20, 25),
            "TARGET: " + selected.targetKills +
            " KILLS | REWARD: " + selected.reward,
            infoStyle
        );

        GUI.enabled =
            selectedMission < manager.unlockedMission;

        if (GUI.Button(
            new Rect(w / 2 - 110, h - 80, 220, 55),
            "START MISSION",
            buttonStyle))
        {
            StartSelectedMission();
        }

        GUI.enabled = true;

        if (GUI.Button(
            new Rect(15, h - 80, 95, 55),
            "BACK",
            buttonStyle))
        {
            missionSelectOpen = false;
        }
    }

    void StartSelectedMission()
    {
        MissionManager manager = MissionManager.Instance;

        if (manager == null)
        {
            Debug.LogError("MISSION MANAGER NOT FOUND!");
            return;
        }

        if (selectedMission >= manager.unlockedMission)
        {
            Debug.Log("MISSION LOCKED!");
            return;
        }

        // Load selected mission without reloading the scene.
        manager.LoadMission(selectedMission);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.totalKills = 0;
            GameManager.Instance.gameEnded = false;
            GameManager.Instance.missionWon = false;
        }

        menuOpen = false;
        missionSelectOpen = false;
        settingsOpen = false;

        Time.timeScale = 1f;

        Debug.Log(
            "GAME STARTED: " +
            manager.CurrentMission.missionName
        );
    }

    void DrawBackButton(float w, float h)
    {
        if (GUI.Button(
            new Rect(w / 2 - 100, h - 90, 200, 55),
            "BACK",
            buttonStyle))
        {
            missionSelectOpen = false;
        }
    }
}
