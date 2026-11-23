using UnityEngine;
using UnityEngine.SceneManagement;

public class MissionFailed : MonoBehaviour
{
    public static MissionFailed Instance;

    private bool missionFailed = false;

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
        titleStyle.fontSize = 40;
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.alignment = TextAnchor.MiddleCenter;
        titleStyle.normal.textColor = Color.red;

        buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 24;
        buttonStyle.fontStyle = FontStyle.Bold;
    }

    public void FailMission()
    {
        if (missionFailed) return;

        missionFailed = true;
        Time.timeScale = 0f;
    }

    void OnGUI()
    {
        if (!missionFailed) return;

        if (titleStyle == null)
            CreateStyles();

        float w = Screen.width;
        float h = Screen.height;

        GUI.Box(
            new Rect(w / 2 - 220, h / 2 - 130, 440, 270),
            ""
        );

        GUI.Label(
            new Rect(w / 2 - 200, h / 2 - 100, 400, 60),
            "MISSION FAILED!",
            titleStyle
        );

        if (GUI.Button(
            new Rect(w / 2 - 130, h / 2 - 10, 260, 55),
            "RETRY MISSION",
            buttonStyle))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(
                SceneManager.GetActiveScene().buildIndex
            );
        }

        if (GUI.Button(
            new Rect(w / 2 - 130, h / 2 + 60, 260, 50),
            "MAIN MENU",
            buttonStyle))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(0);
        }
    }
}
