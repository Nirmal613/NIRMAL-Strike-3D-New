
using UnityEngine;

public class ArmorUpgradeSystem : MonoBehaviour
{
    public static ArmorUpgradeSystem Instance;

    public int armorLevel = 1;
    public int maxArmorLevel = 10;
    public int upgradeCost = 250;
    public float armorBonus = 0f;

    const string LEVEL_KEY = "NS3D_ARMOR_LEVEL";
    const string BONUS_KEY = "NS3D_ARMOR_BONUS";
    const string COST_KEY = "NS3D_ARMOR_COST";

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;

        armorLevel = Mathf.Clamp(
            PlayerPrefs.GetInt(LEVEL_KEY, 1), 1, maxArmorLevel);

        upgradeCost = Mathf.Max(250,
            PlayerPrefs.GetInt(COST_KEY, 250));

        armorBonus = (armorLevel - 1) * 20f;
        PlayerPrefs.SetFloat(BONUS_KEY, armorBonus);
    }

    void Start()
    {
        ApplyArmorLevel();
    }

    void ApplyArmorLevel()
    {
        if (ArmorSystem.Instance == null)
            return;

        ArmorSystem armor = ArmorSystem.Instance;

        armor.maxArmor = 100f + armorBonus;
        armor.currentArmor = armor.maxArmor;
    }

    public bool UpgradeArmor()
    {
        if (armorLevel >= maxArmorLevel ||
            CurrencySystem.Instance == null)
            return false;

        if (!CurrencySystem.Instance.SpendCoins(upgradeCost))
            return false;

        armorLevel++;
        armorBonus = (armorLevel - 1) * 20f;
        upgradeCost += 150;

        ApplyArmorLevel();
        Save();

        return true;
    }

    void Save()
    {
        PlayerPrefs.SetInt(LEVEL_KEY, armorLevel);
        PlayerPrefs.SetFloat(BONUS_KEY, armorBonus);
        PlayerPrefs.SetInt(COST_KEY, upgradeCost);
        PlayerPrefs.Save();
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
