using UnityEngine;

public class ArmorSystem : MonoBehaviour
{
    public static ArmorSystem Instance;

    public float maxArmor = 100f;
    public float currentArmor = 100f;

    public float ArmorPercentage =>
        maxArmor > 0f ? Mathf.Clamp01(currentArmor / maxArmor) : 0f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
        maxArmor = Mathf.Max(0f, maxArmor);
        currentArmor = Mathf.Clamp(currentArmor, 0f, maxArmor);
    }

    public float AbsorbDamage(float damage)
    {
        if (damage <= 0f) return 0f;

        float absorbed = Mathf.Min(currentArmor, damage);
        currentArmor -= absorbed;

        return damage - absorbed;
    }

    public void TakeDamage(float damage)
    {
        float remaining = AbsorbDamage(damage);

        if (remaining > 0f && PlayerHealth.Instance != null)
            PlayerHealth.Instance.TakeDamageDirect(remaining);
    }

    public void RestoreArmor(float amount)
    {
        if (amount <= 0f) return;

        currentArmor = Mathf.Min(maxArmor, currentArmor + amount);
    }

    void OnGUI()
    {
        GUI.Label(new Rect(15, 125, 220, 28),
            "ARMOR: " + Mathf.CeilToInt(currentArmor));

        GUI.Box(new Rect(15, 155, 180, 14), "");
        GUI.Box(new Rect(17, 157, 176f * ArmorPercentage, 10), "");
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
