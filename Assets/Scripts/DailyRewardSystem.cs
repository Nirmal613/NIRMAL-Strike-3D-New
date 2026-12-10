using UnityEngine;
using System;

public class DailyRewardSystem : MonoBehaviour
{
    public static DailyRewardSystem Instance;

    public int dailyCoins = 100;

    const string REWARD_KEY = "NS3D_LAST_REWARD";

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

    public bool CanClaimReward()
    {
        string today = DateTime.UtcNow.ToString("yyyyMMdd");
        string lastClaim = PlayerPrefs.GetString(REWARD_KEY, "");

        return today != lastClaim;
    }

    public bool ClaimReward()
    {
        if (!CanClaimReward())
        {
            Debug.Log("DAILY REWARD ALREADY CLAIMED!");
            return false;
        }

        if (CurrencySystem.Instance == null)
            return false;

        CurrencySystem.Instance.AddCoins(dailyCoins);

        string today = DateTime.UtcNow.ToString("yyyyMMdd");

        PlayerPrefs.SetString(REWARD_KEY, today);
        PlayerPrefs.Save();

        Debug.Log("DAILY REWARD CLAIMED: " + dailyCoins);

        return true;
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
