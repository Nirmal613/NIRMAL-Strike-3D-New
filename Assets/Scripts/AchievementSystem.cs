using UnityEngine;

public class AchievementSystem : MonoBehaviour
{
    public static AchievementSystem Instance;
    public int totalKills, headshots, completedMissions;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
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
        if (totalKills == 100)
            Debug.Log("ACHIEVEMENT UNLOCKED: 100 KILLS!");

        if (headshots == 50)
            Debug.Log("ACHIEVEMENT UNLOCKED: HEADSHOT MASTER!");

        if (completedMissions == 10)
            Debug.Log("ACHIEVEMENT UNLOCKED: MISSION MASTER!");
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
