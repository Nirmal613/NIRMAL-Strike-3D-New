using UnityEngine;

public class CurrencySystem : MonoBehaviour
{
    public static CurrencySystem Instance;

    public int coins = 0;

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
        if (amount <= 0) return;

        coins += amount;
        SaveCoins();
    }

    public bool SpendCoins(int amount)
    {
        if (amount <= 0 || coins < amount)
            return false;

        coins -= amount;
        SaveCoins();

        return true;
    }

    void SaveCoins()
    {
        PlayerPrefs.SetInt("NS3D_COINS", coins);
        PlayerPrefs.Save();
    }

    void LoadCoins()
    {
        coins = PlayerPrefs.GetInt("NS3D_COINS", 0);
    }
}
