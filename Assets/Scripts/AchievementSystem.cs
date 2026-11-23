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
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadProgress();
    }

    public void AddKill()
    {
        totalKills++;
        SaveProgress();
        CheckAchievements();
    }

    public void AddHeadshot()
    {
        headshots++;
        SaveProgress();
        CheckAchievements();
    }

    public void AddMissionComplete()
    {
        completedMissions++;
        SaveProgress();
        CheckAchievements();
    }

    void CheckAchievements()
    {
        if (totalKills >= 100)
            Debug.Log("ACHIEVEMENT: 100 KILLS!");

        if (headshots >= 50)
            Debug.Log("ACHIEVEMENT: HEADSHOT MASTER!");

        if (completedMissions >= 10)
            Debug.Log("ACHIEVEMENT: MISSION MASTER!");
    }

    void SaveProgress()
    {
        PlayerPrefs.SetInt("NS3D_KILLS", totalKills);
        PlayerPrefs.SetInt("NS3D_HEADSHOTS", headshots);
        PlayerPrefs.SetInt("NS3D_MISSIONS", completedMissions);
        PlayerPrefs.Save();
    }

    void LoadProgress()
    {
        totalKills = PlayerPrefs.GetInt("NS3D_KILLS", 0);
        headshots = PlayerPrefs.GetInt("NS3D_HEADSHOTS", 0);
        completedMissions = PlayerPrefs.GetInt("NS3D_MISSIONS", 0);
    }
}
