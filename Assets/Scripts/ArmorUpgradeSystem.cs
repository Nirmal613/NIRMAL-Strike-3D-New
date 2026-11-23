
using UnityEngine;

public class ArmorUpgradeSystem : MonoBehaviour
{
    public static ArmorUpgradeSystem Instance;

    public int armorLevel = 1;
    public int maxArmorLevel = 10;

    public float armorBonus = 20f;
    public int upgradeCost = 250;

    void Awake()
    {
        Instance = this;
        LoadArmor();
    }

    public bool UpgradeArmor()
    {
        if (armorLevel >= maxArmorLevel)
            return false;

        if (CurrencySystem.Instance == null)
            return false;

        if (!CurrencySystem.Instance.SpendCoins(upgradeCost))
            return false;

        armorLevel++;
        armorBonus += 20f;
        upgradeCost += 150;

        SaveArmor();

        return true;
    }

    void SaveArmor()
    {
        PlayerPrefs.SetInt("NS3D_ARMOR_LEVEL", armorLevel);
        PlayerPrefs.SetFloat("NS3D_ARMOR_BONUS", armorBonus);
        PlayerPrefs.SetInt("NS3D_ARMOR_COST", upgradeCost);
        PlayerPrefs.Save();
    }

    void LoadArmor()
    {
        armorLevel = PlayerPrefs.GetInt("NS3D_ARMOR_LEVEL", 1);
        armorBonus = PlayerPrefs.GetFloat("NS3D_ARMOR_BONUS", 20f);
        upgradeCost = PlayerPrefs.GetInt("NS3D_ARMOR_COST", 250);
    }
}
