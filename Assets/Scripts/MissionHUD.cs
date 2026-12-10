using UnityEngine;

public class MissionHUD : MonoBehaviour
{
    GUIStyle titleStyle;
    GUIStyle infoStyle;

    void OnGUI()
    {
        if (Time.timeScale <= 0f) return;

        if (titleStyle == null)
        {
            titleStyle = new GUIStyle(GUI.skin.label);
            titleStyle.fontSize = 22;
            titleStyle.fontStyle = FontStyle.Bold;
            titleStyle.normal.textColor = Color.yellow;

            infoStyle = new GUIStyle(GUI.skin.label);
            infoStyle.fontSize = 17;
            infoStyle.normal.textColor = Color.white;
        }

        MissionManager manager = MissionManager.Instance;

        GUI.Label(new Rect(15, 15, 250, 30),
            "NIRMAL STRIKE 3D", titleStyle);

        if (manager != null && manager.CurrentMission != null)
        {
            GUI.Label(new Rect(15, 48, 300, 25),
                "MISSION: " + manager.CurrentMission.missionName,
                infoStyle);

            GUI.Label(new Rect(15, 75, 250, 25),
                "KILLS: " + manager.missionKills + "/" +
                manager.CurrentMission.targetKills, infoStyle);

            GUI.Label(new Rect(15, 102, 250, 25),
                "TIME: " + Mathf.CeilToInt(manager.remainingTime),
                infoStyle);
        }

        if (CurrencySystem.Instance != null)
        {
            GUI.Label(new Rect(Screen.width - 160, 15, 150, 30),
                "COINS: " + CurrencySystem.Instance.coins,
                infoStyle);
        }
    }
}
