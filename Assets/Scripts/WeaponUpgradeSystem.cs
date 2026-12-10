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
            Destroy(this);
            return;
        }

        Instance = this;

        weaponLevel = PlayerPrefs.GetInt("NS3D_WEAPON_LEVEL", 1);
        damage = PlayerPrefs.GetFloat("NS3D_WEAPON_DAMAGE", 25f);
        upgradeCost = PlayerPrefs.GetInt("NS3D_WEAPON_COST", 200);
    }

    public bool UpgradeWeapon()
    {
        if (weaponLevel >= maxLevel ||
            CurrencySystem.Instance == null ||
            !CurrencySystem.Instance.SpendCoins(upgradeCost))
            return false;

        weaponLevel++;
        damage += 10f;
        upgradeCost += 150;

        Save();
        return true;
    }

    public int GetUpgradedDamage(int baseDamage)
    {
        int bonus = Mathf.Max(0, Mathf.RoundToInt(damage - 25f));
        return Mathf.Max(1, baseDamage + bonus);
    }

    void Save()
    {
        PlayerPrefs.SetInt("NS3D_WEAPON_LEVEL", weaponLevel);
        PlayerPrefs.SetFloat("NS3D_WEAPON_DAMAGE", damage);
        PlayerPrefs.SetInt("NS3D_WEAPON_COST", upgradeCost);
        PlayerPrefs.Save();
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
