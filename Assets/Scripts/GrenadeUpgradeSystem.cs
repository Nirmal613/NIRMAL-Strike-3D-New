using UnityEngine;

public class GrenadeUpgradeSystem : MonoBehaviour
{
    public static GrenadeUpgradeSystem Instance;

    public int grenadeLevel = 1;
    public int maxLevel = 10;

    public float explosionRadius = 5f;
    public float explosionDamage = 100f;

    public int upgradeCost = 200;

    void Awake()
    {
        Instance = this;
        LoadUpgrade();
    }

    public bool UpgradeGrenade()
    {
        if (grenadeLevel >= maxLevel)
            return false;

        if (CurrencySystem.Instance == null)
            return false;

        if (!CurrencySystem.Instance.SpendCoins(upgradeCost))
            return false;

        grenadeLevel++;
        explosionRadius += 1f;
        explosionDamage += 25f;
        upgradeCost += 150;

        SaveUpgrade();

        return true;
    }

    void SaveUpgrade()
    {
        PlayerPrefs.SetInt("NS3D_GRENADE_LEVEL", grenadeLevel);
        PlayerPrefs.SetFloat("NS3D_GRENADE_RADIUS", explosionRadius);
        PlayerPrefs.SetFloat("NS3D_GRENADE_DAMAGE", explosionDamage);
        PlayerPrefs.SetInt("NS3D_GRENADE_COST", upgradeCost);
        PlayerPrefs.Save();
    }

    void LoadUpgrade()
    {
        grenadeLevel = PlayerPrefs.GetInt("NS3D_GRENADE_LEVEL", 1);
        explosionRadius = PlayerPrefs.GetFloat("NS3D_GRENADE_RADIUS", 5f);
        explosionDamage = PlayerPrefs.GetFloat("NS3D_GRENADE_DAMAGE", 100f);
        upgradeCost = PlayerPrefs.GetInt("NS3D_GRENADE_COST", 200);
    }
}
