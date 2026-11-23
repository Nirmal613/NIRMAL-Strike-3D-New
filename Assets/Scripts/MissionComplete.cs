using UnityEngine;
using UnityEngine.SceneManagement;

public class MissionComplete : MonoBehaviour
{
    public static MissionComplete Instance;

    private bool missionCompleted = false;

    private GUIStyle titleStyle;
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
        titleStyle.fontSize = 38;
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.alignment = TextAnchor.MiddleCenter;
        titleStyle.normal.textColor = Color.yellow;

        buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 24;
        buttonStyle.fontStyle = FontStyle.Bold;
    }

    public void CompleteMission()
    {
        if (missionCompleted) return;

        missionCompleted = true;
        Time.timeScale = 0f;
    }

    void OnGUI()
    {
        if (!missionCompleted) return;

        if (titleStyle == null)
            CreateStyles();

        float w = Screen.width;
        float h = Screen.height;

        GUI.Box(
            new Rect(w / 2 - 220, h / 2 - 140, 440, 280),
            ""
        );

        GUI.Label(
            new Rect(w / 2 - 200, h / 2 - 110, 400, 65),
            "MISSION COMPLETE!",
            titleStyle
        );

        if (GUI.Button(
            new Rect(w / 2 - 130, h / 2, 260, 55),
            "NEXT MISSION",
            buttonStyle))
        {
            Time.timeScale = 1f;

            if (MissionManager.Instance != null)
            {
                MissionManager.Instance.currentMission++;
            }

            SceneManager.LoadScene(
                SceneManager.GetActiveScene().buildIndex
            );
        }

        if (GUI.Button(
            new Rect(w / 2 - 130, h / 2 + 70, 260, 50),
            "MAIN MENU",
            buttonStyle))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(0);
        }
    }
}
