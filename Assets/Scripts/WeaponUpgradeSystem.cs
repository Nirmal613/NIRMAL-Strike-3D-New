using UnityEngine;

public class WeaponUpgradeSystem : MonoBehaviour
{
    public static WeaponUpgradeSystem Instance;

    public int weaponLevel = 1;
    public int maxLevel = 10;

    public float damage = 25f;
    public int upgradeCost = 200;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        LoadUpgrade();
    }

    public bool UpgradeWeapon()
    {
        if (weaponLevel >= maxLevel)
            return false;

        if (CurrencySystem.Instance == null)
            return false;

        if (!CurrencySystem.Instance.SpendCoins(upgradeCost))
            return false;

        weaponLevel++;
        damage += 10f;
        upgradeCost += 150;

        SaveUpgrade();

        Debug.Log("WEAPON UPGRADED: " + weaponLevel);

        return true;
    }

    void SaveUpgrade()
    {
        PlayerPrefs.SetInt("NS3D_WEAPON_LEVEL", weaponLevel);
        PlayerPrefs.SetFloat("NS3D_WEAPON_DAMAGE", damage);
        PlayerPrefs.SetInt("NS3D_WEAPON_COST", upgradeCost);
        PlayerPrefs.Save();
    }

    void LoadUpgrade()
    {
        weaponLevel = PlayerPrefs.GetInt("NS3D_WEAPON_LEVEL", 1);
        damage = PlayerPrefs.GetFloat("NS3D_WEAPON_DAMAGE", 25f);
        upgradeCost = PlayerPrefs.GetInt("NS3D_WEAPON_COST", 200);
    }
}
