using UnityEngine;

public class CurrencySystem : MonoBehaviour
{
    public static CurrencySystem Instance;

    public int coins;

    const string COIN_KEY = "NS3D_COINS";

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadCoins();
    }

    public void AddCoins(int amount)
    {
        if (amount <= 0)
            return;

        coins += amount;
        SaveCoins();

        Debug.Log("COINS ADDED: " + amount);
    }

    public bool SpendCoins(int amount)
    {
        if (amount <= 0 || coins < amount)
            return false;

        coins -= amount;
        SaveCoins();

        return true;
    }

    public int GetCoins()
    {
        return coins;
    }

    public void SaveCoins()
    {
        PlayerPrefs.SetInt(COIN_KEY, coins);
        PlayerPrefs.Save();
    }

    public void LoadCoins()
    {
        coins = PlayerPrefs.GetInt(COIN_KEY, 0);
    }

    public void ResetCoins()
    {
        coins = 0;
        SaveCoins();
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
