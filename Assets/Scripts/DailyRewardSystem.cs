using UnityEngine;
using System;

public class DailyRewardSystem : MonoBehaviour
{
    public static DailyRewardSystem Instance;

    public int dailyCoins = 100;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public bool ClaimReward()
    {
        string today = DateTime.UtcNow.ToString("yyyyMMdd");

        string lastClaim =
            PlayerPrefs.GetString("NS3D_LAST_REWARD", "");

        if (lastClaim == today)
        {
            Debug.Log("Daily reward already claimed!");
            return false;
        }

        if (CurrencySystem.Instance == null)
            return false;

        CurrencySystem.Instance.AddCoins(dailyCoins);

        PlayerPrefs.SetString("NS3D_LAST_REWARD", today);
        PlayerPrefs.Save();

        Debug.Log("Daily reward claimed!");

        return true;
    }
}
