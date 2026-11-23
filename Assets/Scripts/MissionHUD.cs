
using UnityEngine;

public class MissionHUD : MonoBehaviour
{
    public static MissionHUD Instance;

    private GUIStyle titleStyle;
    private GUIStyle infoStyle;
    private GUIStyle buttonStyle;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        CreateStyles();
    }

    void CreateStyles()
    {
        titleStyle = new GUIStyle();
        titleStyle.fontSize = 28;
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.normal.textColor = Color.yellow;

        infoStyle = new GUIStyle();
        infoStyle.fontSize = 20;
        infoStyle.normal.textColor = Color.white;

        buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 20;
        buttonStyle.fontStyle = FontStyle.Bold;
    }

    void OnGUI()
    {
        if (titleStyle == null)
            CreateStyles();

        float width = Screen.width;

        GUI.Box(
            new Rect(10, 10, 270, 125),
            ""
        );

        GUI.Label(
            new Rect(20, 15, 250, 35),
            "NIRMAL STRIKE",
            titleStyle
        );

        int mission = 1;

        if (MissionManager.Instance != null)
        {
            mission =
                MissionManager.Instance.currentMission + 1;
        }

        GUI.Label(
            new Rect(20, 55, 250, 30),
            "MISSION: " + mission,
            infoStyle
        );

        int enemies = 0;

        if (EnemySpawner.Instance != null)
        {
            enemies = GameObject.FindGameObjectsWithTag("Enemy").Length;
        }

        GUI.Label(
            new Rect(20, 85, 250, 30),
            "ENEMIES: " + enemies,
            infoStyle
        );

        GUI.Box(
            new Rect(width - 180, 10, 170, 55),
            "MISSION STATUS"
        );

        if (GUI.Button(
            new Rect(width - 165, 75, 140, 45),
            "PAUSE",
            buttonStyle))
        {
            Time.timeScale = 0f;
        }
    }
}
