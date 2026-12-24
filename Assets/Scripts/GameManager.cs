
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

    private bool stylesInitialized = false;\n\n    private Texture2D MakeUiTexture(Color color)\n    {\n        Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);\n        texture.SetPixel(0, 0, color); texture.Apply(); return texture;\n    }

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
        buttonStyle.fontStyle = FontStyle.Bold;\n        buttonStyle.alignment = TextAnchor.MiddleCenter;\n        buttonStyle.normal.textColor = Color.white;\n        buttonStyle.normal.background = MakeUiTexture(new Color(0.08f, 0.42f, 0.48f, 0.98f));\n        buttonStyle.hover.background = MakeUiTexture(new Color(0.12f, 0.62f, 0.55f, 1f));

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
        float cx = Screen.width * 0.5f, cy = Screen.height * 0.5f;
        float scale = Mathf.Clamp(Screen.height / 800f, 0.75f, 1.25f);
        float panelW = Mathf.Min(470f, Screen.width - 28f), panelH = 300f * scale;
        Rect panel = new Rect(cx-panelW*0.5f, cy-panelH*0.5f, panelW, panelH);
        Color old = GUI.color;
        GUI.color = missionWon ? new Color(0.07f,0.38f,0.25f,0.97f) : new Color(0.48f,0.12f,0.13f,0.97f);
        GUI.Box(panel, ""); GUI.color = old;
        gameOverStyle.normal.textColor = missionWon ? new Color(0.55f,1f,0.72f) : new Color(1f,0.62f,0.55f);
        GUI.Label(new Rect(panel.x+10,panel.y+20,panelW-20,58), missionWon ? "MISSION COMPLETE!" : "MISSION FAILED!", gameOverStyle);
        GUI.Label(new Rect(panel.x+10,panel.y+78,panelW-20,40), "TOTAL KILLS: "+totalKills+"/"+targetKills, gameOverStyle);
        MissionManager mm = MissionManager.Instance;
        float bw = Mathf.Min(290f,panelW-48f), bh=48f*scale, bx=cx-bw*0.5f, by=panel.y+138f*scale;
        if (missionWon && mm != null && mm.currentMission < mm.missions.Length-1)
        {
            if (GUI.Button(new Rect(bx,by,bw,bh),"NEXT MISSION")) { mm.NextMission(); RestartScene(); }
            by += bh + 18f*scale;
        }
        else if (!missionWon)
        {
            if (GUI.Button(new Rect(bx,by,bw,bh),"RETRY MISSION")) { if(mm!=null) mm.RetryMission(); RestartScene(); }
            by += bh + 18f*scale;
        }
        if (GUI.Button(new Rect(bx,by,bw,bh),"RESTART MISSION"))
        {
            if(mm!=null) mm.RetryMission();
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
