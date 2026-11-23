using UnityEngine;

public class ShopSystem : MonoBehaviour
{
    public static ShopSystem Instance;

    public int healthPackCost = 100;
    public int ammoPackCost = 150;
    public int grenadeCost = 200;

    void Awake()
    {
        Instance = this;
    }

    public bool BuyHealthPack()
    {
        if (!Buy(healthPackCost))
            return false;

        if (PlayerHealth.Instance != null)
            PlayerHealth.Instance.Heal(50f);

        return true;
    }

    public bool BuyAmmoPack()
    {
        if (!Buy(ammoPackCost))
            return false;

        Debug.Log("AMMO PURCHASED");

        return true;
    }

    public bool BuyGrenade()
    {
        if (!Buy(grenadeCost))
            return false;

        Debug.Log("GRENADE PURCHASED");

        return true;
    }

    bool Buy(int cost)
    {
        if (CurrencySystem.Instance == null)
            return false;

        return CurrencySystem.Instance.SpendCoins(cost);
    }
}
