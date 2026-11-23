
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

        if (targetKills > 0 &&
            totalKills >= targetKills)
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
        totalKills = 0;
        gameEnded = false;
        missionWon = false;

        Time.timeScale = 1f;

        if (playerHealth != null)
            playerHealth.RestoreFullHealth();

        Debug.Log("GAME RESET");
    }

    public void RestartScene()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    void OnGUI()
    {
        if (hudStyle == null)
        {
            hudStyle = new GUIStyle(GUI.skin.label);
            hudStyle.fontSize = 22;
            hudStyle.fontStyle = FontStyle.Bold;
            hudStyle.normal.textColor = Color.white;

            gameOverStyle = new GUIStyle(GUI.skin.label);
            gameOverStyle.fontSize = 34;
            gameOverStyle.alignment = TextAnchor.MiddleCenter;
            gameOverStyle.fontStyle = FontStyle.Bold;
            gameOverStyle.normal.textColor = Color.white;

            buttonStyle = new GUIStyle(GUI.skin.button);
            buttonStyle.fontSize = 22;
            buttonStyle.fontStyle = FontStyle.Bold;
        }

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

        GUI.Label(
            new Rect(20, 20, 300, 35),
            "KILLS: " + totalKills + "/" + targetKills,
            hudStyle
        );

        if (playerHealth != null)
        {
            float barWidth = 220f;
            float healthPercent =
                playerHealth.HealthPercentage;

            GUI.Label(
                new Rect(20, 60, 250, 30),
                "PLAYER HEALTH",
                hudStyle
            );

            GUI.Box(
                new Rect(20, 95, barWidth, 22),
                ""
            );

            Color oldColor = GUI.color;

            GUI.color = Color.green;

            GUI.Box(
                new Rect(
                    22,
                    97,
                    (barWidth - 4) * healthPercent,
                    18
                ),
                ""
            );

            GUI.color = oldColor;

            GUI.Label(
                new Rect(250, 90, 100, 30),
                Mathf.RoundToInt(
                    playerHealth.currentHealth
                ) + " HP",
                hudStyle
            );
        }
    }

    void DrawGameOver()
    {
        float centerX = Screen.width / 2f;
        float centerY = Screen.height / 2f;

        string message = missionWon
            ? "MISSION COMPLETE!"
            : "MISSION FAILED!";

        GUI.Label(
            new Rect(
                centerX - 220,
                centerY - 100,
                440,
                60
            ),
            message,
            gameOverStyle
        );

        GUI.Label(
            new Rect(
                centerX - 150,
                centerY - 35,
                300,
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
            Instance = null;
    }
}
