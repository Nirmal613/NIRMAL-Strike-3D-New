
using UnityEngine;

public class ShopSystem : MonoBehaviour
{
    public static ShopSystem Instance;

    public int healthPackCost = 100;
    public int ammoPackCost = 150;
    public int armorPackCost = 200;

    public int ammoPackAmount = 60;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
    }

    bool Purchase(int cost)
    {
        return CurrencySystem.Instance != null &&
               CurrencySystem.Instance.SpendCoins(cost);
    }

    public bool BuyHealthPack()
    {
        if (PlayerHealth.Instance == null)
            return false;

        if (!Purchase(healthPackCost))
            return false;

        PlayerHealth.Instance.Heal(50f);

        return true;
    }

    public bool BuyAmmoPack()
    {
        if (GunController.Instance == null)
            return false;

        if (!Purchase(ammoPackCost))
            return false;

        GunController.Instance.AddReserveAmmo(ammoPackAmount);

        return true;
    }

    public bool BuyArmorPack()
    {
        if (ArmorSystem.Instance == null)
            return false;

        if (!Purchase(armorPackCost))
            return false;

        ArmorSystem.Instance.RestoreArmor(50f);

        return true;
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
