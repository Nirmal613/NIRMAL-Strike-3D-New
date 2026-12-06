
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Mission")]
    public int targetKills = 3;
    public int totalKills = 0;

    [Header("Game Status")]
    public bool gameEnded = false;
    public bool missionWon = false;

    private PlayerHealth playerHealth;

    private GUIStyle hudStyle;
    private GUIStyle gameOverStyle;
    private GUIStyle buttonStyle;

    private bool stylesInitialized = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f;

        FindPlayerHealth();
        LoadMissionTarget();

        targetKills = Mathf.Max(1, targetKills);
        totalKills = Mathf.Max(0, totalKills);
    }

    void FindPlayerHealth()
    {
        playerHealth = FindObjectOfType<PlayerHealth>();
    }

    void LoadMissionTarget()
    {
        if (MissionManager.Instance == null)
            return;

        var manager = MissionManager.Instance;

        if (manager.missions == null ||
            manager.missions.Length == 0)
            return;

        int index = Mathf.Clamp(
            manager.currentMission,
            0,
            manager.missions.Length - 1
        );

        targetKills = Mathf.Max(
            1,
            manager.missions[index].targetKills
        );
    }

    public void RegisterKill()
    {
        if (gameEnded)
            return;

        totalKills++;

        Debug.Log(
            "TOTAL KILLS: " +
            totalKills + "/" + targetKills
        );

        if (totalKills >= targetKills)
        {
            EndGame(true);
        }
    }

    public void EndGame(bool won)
    {
        if (gameEnded)
            return;

        gameEnded = true;
        missionWon = won;

        Debug.Log(
            won ? "MISSION COMPLETE!" : "MISSION FAILED!"
        );

        Time.timeScale = 0f;
    }

    public void ResetGame()
    {
        RestartScene();
    }

    public void RestartScene()
    {
        Time.timeScale = 1f;

        Scene activeScene = SceneManager.GetActiveScene();

        SceneManager.LoadScene(activeScene.buildIndex);
    }

    void InitializeStyles()
    {
        if (stylesInitialized)
            return;

        int fontSize = Mathf.Clamp(
            Screen.height / 35,
            14,
            28
        );

        hudStyle = new GUIStyle(GUI.skin.label);
        hudStyle.fontSize = fontSize;
        hudStyle.fontStyle = FontStyle.Bold;
        hudStyle.normal.textColor = Color.white;

        gameOverStyle = new GUIStyle(GUI.skin.label);
        gameOverStyle.fontSize = Mathf.Clamp(
            Screen.height / 18,
            22,
            42
        );
        gameOverStyle.alignment = TextAnchor.MiddleCenter;
        gameOverStyle.fontStyle = FontStyle.Bold;
        gameOverStyle.normal.textColor = Color.white;

        buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = fontSize;
        buttonStyle.fontStyle = FontStyle.Bold;

        stylesInitialized = true;
    }

    void OnGUI()
    {
        InitializeStyles();

        if (!gameEnded)
        {
            DrawHUD();
        }
        else
        {
            DrawGameOver();
        }
    }

    void DrawHUD()
    {
        if (playerHealth == null)
            FindPlayerHealth();

        float scale = Mathf.Clamp(
            Screen.height / 800f,
            0.75f,
            1.5f
        );

        float barWidth = 200f * scale;

        GUI.Label(
            new Rect(15, 15, 300, 35),
            "KILLS: " + totalKills + "/" + targetKills,
            hudStyle
        );

        if (playerHealth == null)
            return;

        GUI.Label(
            new Rect(15, 55, 250, 30),
            "PLAYER HEALTH",
            hudStyle
        );

        GUI.Box(
            new Rect(15, 90, barWidth, 22),
            ""
        );

        float healthPercent = Mathf.Clamp01(
            playerHealth.HealthPercentage
        );

        Color oldColor = GUI.color;

        GUI.color = Color.green;

        GUI.Box(
            new Rect(
                17,
                92,
                (barWidth - 4) * healthPercent,
                18
            ),
            ""
        );

        GUI.color = oldColor;

        GUI.Label(
            new Rect(
                barWidth + 25,
                85,
                110,
                35
            ),
            Mathf.RoundToInt(
                playerHealth.currentHealth
            ) + " HP",
            hudStyle
        );
    }

    void DrawGameOver()
    {
        float centerX = Screen.width / 2f;
        float centerY = Screen.height / 2f;

        float panelWidth = Mathf.Min(
            440f,
            Screen.width - 30f
        );

        string message = missionWon
            ? "MISSION COMPLETE!"
            : "MISSION FAILED!";

        GUI.Label(
            new Rect(
                centerX - panelWidth / 2f,
                centerY - 100,
                panelWidth,
                60
            ),
            message,
            gameOverStyle
        );

        GUI.Label(
            new Rect(
                centerX - panelWidth / 2f,
                centerY - 35,
                panelWidth,
                40
            ),
            "TOTAL KILLS: " + totalKills,
            gameOverStyle
        );

        if (GUI.Button(
            new Rect(
                centerX - 100,
                centerY + 35,
                200,
                55
            ),
            "RESTART",
            buttonStyle
        ))
        {
            RestartScene();
        }
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
