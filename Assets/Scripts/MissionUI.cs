using UnityEngine;

public class MissionUI : MonoBehaviour
{
    void OnGUI()
    {
        MissionManager manager = MissionManager.Instance;
        if (manager == null || manager.CurrentMission == null) return;

        float cx = Screen.width / 2f;
        float cy = Screen.height / 2f;

        GUI.skin.button.fontSize = 20;
        GUI.skin.label.fontSize = 20;

        if (manager.missionCompleted)
        {
            GUI.Box(new Rect(cx - 170, cy - 100, 340, 210),
                "MISSION COMPLETE!");

            GUI.Label(new Rect(cx - 130, cy - 45, 260, 35),
                "REWARD: " + manager.CurrentMission.reward);

            if (GUI.Button(new Rect(cx - 100, cy + 15, 200, 50),
                "NEXT MISSION"))
            {
                manager.NextMission();

                if (GameManager.Instance != null)
                    GameManager.Instance.RestartScene();
            }
        }

        if (manager.missionFailed)
        {
            GUI.Box(new Rect(cx - 170, cy - 90, 340, 180),
                "MISSION FAILED!");

            if (GUI.Button(new Rect(cx - 100, cy + 5, 200, 50),
                "RETRY"))
            {
                manager.RetryMission();

                if (GameManager.Instance != null)
                    GameManager.Instance.RestartScene();
            }
        }
    }
}
