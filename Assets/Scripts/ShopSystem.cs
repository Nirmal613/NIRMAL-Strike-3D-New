using UnityEngine;

public class ShopSystem : MonoBehaviour
{
    public static ShopSystem Instance;

    public int healthPackCost = 100;
    public int ammoPackCost = 150;
    public int armorPackCost = 200;

    void Awake()
    {
        Instance = this;
    }

    bool Purchase(int cost)
    {
        return CurrencySystem.Instance != null &&
               CurrencySystem.Instance.SpendCoins(cost);
    }

    public bool BuyHealthPack()
    {
        if (!Purchase(healthPackCost)) return false;

        if (PlayerHealth.Instance != null)
            PlayerHealth.Instance.Heal(50f);

        return true;
    }

    public bool BuyAmmoPack()
    {
        if (!Purchase(ammoPackCost)) return false;

        WeaponReloadSystem reload = WeaponReloadSystem.Instance;
        if (reload != null)
            reload.AddAmmo(60);

        return true;
    }

    public bool BuyArmorPack()
    {
        if (!Purchase(armorPackCost)) return false;

        if (ArmorSystem.Instance != null)
            ArmorSystem.Instance.RestoreArmor(50f);

        return true;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
