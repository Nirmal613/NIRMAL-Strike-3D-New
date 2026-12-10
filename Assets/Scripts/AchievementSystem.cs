using UnityEngine;

public class AchievementSystem : MonoBehaviour
{
    public static AchievementSystem Instance;

    public int totalKills;
    public int headshots;
    public int completedMissions;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;

        totalKills = PlayerPrefs.GetInt("NS3D_KILLS", 0);
        headshots = PlayerPrefs.GetInt("NS3D_HEADSHOTS", 0);
        completedMissions = PlayerPrefs.GetInt("NS3D_MISSIONS", 0);
    }

    public void AddKill()
    {
        totalKills++;
        Save();
        Check();
    }

    public void AddHeadshot()
    {
        headshots++;
        Save();
        Check();
    }

    public void AddMissionComplete()
    {
        completedMissions++;
        Save();
        Check();
    }

    void Save()
    {
        PlayerPrefs.SetInt("NS3D_KILLS", totalKills);
        PlayerPrefs.SetInt("NS3D_HEADSHOTS", headshots);
        PlayerPrefs.SetInt("NS3D_MISSIONS", completedMissions);
        PlayerPrefs.Save();
    }

    void Check()
    {
        if (totalKills >= 100 &&
            PlayerPrefs.GetInt("ACH_100_KILLS", 0) == 0)
        {
            PlayerPrefs.SetInt("ACH_100_KILLS", 1);
            Debug.Log("ACHIEVEMENT: 100 KILLS!");
        }

        if (headshots >= 50 &&
            PlayerPrefs.GetInt("ACH_50_HEADSHOTS", 0) == 0)
        {
            PlayerPrefs.SetInt("ACH_50_HEADSHOTS", 1);
            Debug.Log("ACHIEVEMENT: HEADSHOT MASTER!");
        }

        if (completedMissions >= 10 &&
            PlayerPrefs.GetInt("ACH_10_MISSIONS", 0) == 0)
        {
            PlayerPrefs.SetInt("ACH_10_MISSIONS", 1);
            Debug.Log("ACHIEVEMENT: MISSION MASTER!");
        }

        PlayerPrefs.Save();
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
