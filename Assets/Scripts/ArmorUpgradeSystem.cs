using UnityEngine;

public class ArmorUpgradeSystem : MonoBehaviour
{
    public static ArmorUpgradeSystem Instance;
    public int armorLevel = 1;
    public int maxArmorLevel = 10;
    public int upgradeCost = 250;
    public float armorBonus = 20f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        armorLevel = PlayerPrefs.GetInt("NS3D_ARMOR_LEVEL", 1);
        armorBonus = PlayerPrefs.GetFloat("NS3D_ARMOR_BONUS", 20f);
        upgradeCost = PlayerPrefs.GetInt("NS3D_ARMOR_COST", 250);
    }

    public bool UpgradeArmor()
    {
        if (armorLevel >= maxArmorLevel ||
            CurrencySystem.Instance == null ||
            !CurrencySystem.Instance.SpendCoins(upgradeCost))
            return false;

        armorLevel++;
        armorBonus += 20f;
        upgradeCost += 150;

        if (ArmorSystem.Instance != null)
        {
            ArmorSystem.Instance.maxArmor += 20f;
            ArmorSystem.Instance.RestoreArmor(20f);
        }

        Save();
        return true;
    }

    void Save()
    {
        PlayerPrefs.SetInt("NS3D_ARMOR_LEVEL", armorLevel);
        PlayerPrefs.SetFloat("NS3D_ARMOR_BONUS", armorBonus);
        PlayerPrefs.SetInt("NS3D_ARMOR_COST", upgradeCost);
        PlayerPrefs.Save();
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
