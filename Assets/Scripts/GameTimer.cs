using UnityEngine;

public class GameTimer : MonoBehaviour
{
    public static GameTimer Instance;

    public float timeLimit = 300f;

    private float remainingTime;
    private bool timerRunning = true;

    private GUIStyle timerStyle;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        remainingTime = timeLimit;

        timerStyle = new GUIStyle();
        timerStyle.fontSize = 26;
        timerStyle.fontStyle = FontStyle.Bold;
        timerStyle.normal.textColor = Color.white;
    }

    void Update()
    {
        if (!timerRunning || Time.timeScale == 0f)
            return;

        if (remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;
        }
        else
        {
            remainingTime = 0;
            timerRunning = false;

            if (MissionFailed.Instance != null)
            {
                MissionFailed.Instance.FailMission();
            }
        }
    }

    public void PauseTimer()
    {
        timerRunning = false;
    }

    public void ResumeTimer()
    {
        timerRunning = true;
    }

    public void ResetTimer()
    {
        remainingTime = timeLimit;
        timerRunning = true;
    }

    void OnGUI()
    {
        int minutes = Mathf.FloorToInt(
            remainingTime / 60f
        );

        int seconds = Mathf.FloorToInt(
            remainingTime % 60f
        );

        string timeText = string.Format(
            "{0:00}:{1:00}",
            minutes,
            seconds
        );

        GUI.Label(
            new Rect(
                Screen.width - 180,
                130,
                160,
                45
            ),
            "TIME: " + timeText,
            timerStyle
        );
    }
}
