using UnityEngine;

public class ArmorSystem : MonoBehaviour
{
    public static ArmorSystem Instance;
    public float maxArmor = 100f;
    public float currentArmor = 100f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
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
            PlayerHealth.Instance.TakeDamage(remaining);
    }

    public void RestoreArmor(float amount)
    {
        currentArmor = Mathf.Clamp(currentArmor + amount, 0f, maxArmor);
    }

    public float ArmorPercentage
    {
        get { return maxArmor > 0 ? currentArmor / maxArmor : 0f; }
    }

    void OnGUI()
    {
        GUI.Label(new Rect(15, 125, 220, 28),
            "ARMOR: " + Mathf.CeilToInt(currentArmor));
        GUI.Box(new Rect(15, 155, 180, 14), "");
        GUI.Box(new Rect(17, 157, 176 * ArmorPercentage, 10), "");
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
