using UnityEngine;
using System.Collections;

public class KillStreakSystem : MonoBehaviour
{
    public static KillStreakSystem Instance;

    public int currentStreak = 0;
    public int bestStreak = 0;

    public float streakResetTime = 5f;

    private float lastKillTime;
    private string announcement = "";

    private GUIStyle streakStyle;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        streakStyle = new GUIStyle();
        streakStyle.fontSize = 32;
        streakStyle.fontStyle = FontStyle.Bold;
        streakStyle.alignment = TextAnchor.MiddleCenter;
        streakStyle.normal.textColor = Color.yellow;
    }

    void Update()
    {
        if (currentStreak > 0 &&
            Time.time - lastKillTime > streakResetTime)
        {
            currentStreak = 0;
            announcement = "";
        }
    }

    public void RegisterKill()
    {
        currentStreak++;
        lastKillTime = Time.time;

        if (currentStreak > bestStreak)
            bestStreak = currentStreak;

        if (currentStreak == 3)
            announcement = "TRIPLE KILL!";
        else if (currentStreak == 5)
            announcement = "RAMPAGE!";
        else if (currentStreak == 10)
            announcement = "UNSTOPPABLE!";
        else
            announcement = "KILL STREAK x" + currentStreak;

        Debug.Log(announcement);
    }

    public void ResetStreak()
    {
        currentStreak = 0;
        announcement = "";
    }

    void OnGUI()
    {
        if (string.IsNullOrEmpty(announcement))
            return;

        if (streakStyle == null)
            Start();

        GUI.Label(
            new Rect(
                0,
                Screen.height * 0.3f,
                Screen.width,
                60
            ),
            announcement,
            streakStyle
        );
    }
}
