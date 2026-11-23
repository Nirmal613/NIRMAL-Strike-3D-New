using UnityEngine;

public class MissionUI : MonoBehaviour
{
    void OnGUI()
    {
        MissionManager manager = MissionManager.Instance;

        if (manager == null) return;

        float w = Screen.width;
        float h = Screen.height;

        GUI.skin.label.fontSize = 22;
        GUI.skin.button.fontSize = 20;

        var mission = manager.missions[manager.currentMission];

        GUI.Box(new Rect(15, 170, 280, 45),
            "MISSION " + (manager.currentMission + 1));

        GUI.Box(new Rect(15, 220, 280, 45),
            mission.missionName);

        GUI.Box(new Rect(15, 270, 280, 45),
            "KILLS: " + manager.missionKills +
            "/" + mission.targetKills);

        GUI.Box(new Rect(15, 320, 280, 45),
            "TIME: " + Mathf.CeilToInt(manager.remainingTime));

        if (manager.missionCompleted)
        {
            GUI.Box(new Rect(w / 2 - 180, h / 2 - 130,
                360, 260), "MISSION COMPLETE!");

            GUI.Label(new Rect(w / 2 - 130, h / 2 - 65,
                260, 40), "REWARD: " + mission.reward);

            if (manager.currentMission == 29)
            {
                GUI.Label(new Rect(w / 2 - 130, h / 2 - 25,
                    260, 35), "YOU COMPLETED ALL 30 MISSIONS!");
            }
            else if (GUI.Button(new Rect(w / 2 - 100,
                h / 2 + 15, 200, 55), "NEXT MISSION"))
            {
                manager.NextMission();

                if (GameManager.Instance != null)
                    GameManager.Instance.ResetGame();
            }
        }

        if (manager.missionFailed)
        {
            GUI.Box(new Rect(w / 2 - 180, h / 2 - 100,
                360, 200), "MISSION FAILED!");

            if (GUI.Button(new Rect(w / 2 - 100,
                h / 2, 200, 55), "RETRY"))
            {
                manager.RetryMission();

                if (GameManager.Instance != null)
                    GameManager.Instance.ResetGame();
            }
        }
    }
}
