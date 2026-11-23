using UnityEngine;

public class GameStatistics : MonoBehaviour
{
    public static GameStatistics Instance;

    public int totalKills;
    public int totalDeaths;
    public int shotsFired;
    public int bulletsHit;
    public int totalHeadshots;

    public int bestKillStreak;

    public float Accuracy
    {
        get
        {
            if (shotsFired <= 0)
                return 0f;

            return (float)bulletsHit /
                   shotsFired * 100f;
        }
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void RegisterKill()
    {
        totalKills++;
    }

    public void RegisterDeath()
    {
        totalDeaths++;
    }

    public void RegisterShot()
    {
        shotsFired++;
    }

    public void RegisterHit()
    {
        bulletsHit++;
    }

    public void RegisterHeadshot()
    {
        totalHeadshots++;
    }

    public void UpdateBestStreak(int streak)
    {
        if (streak > bestKillStreak)
            bestKillStreak = streak;
    }

    public void ResetStatistics()
    {
        totalKills = 0;
        totalDeaths = 0;
        shotsFired = 0;
        bulletsHit = 0;
        totalHeadshots = 0;
        bestKillStreak = 0;
    }
}
