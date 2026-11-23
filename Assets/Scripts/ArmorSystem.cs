using UnityEngine;

public class ArmorSystem : MonoBehaviour
{
    public static ArmorSystem Instance;

    public float maxArmor = 100f;
    public float currentArmor = 100f;

    private GUIStyle armorStyle;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        currentArmor = maxArmor;

        armorStyle = new GUIStyle();
        armorStyle.fontSize = 22;
        armorStyle.fontStyle = FontStyle.Bold;
        armorStyle.normal.textColor = Color.white;
    }

    public void TakeDamage(float damage)
    {
        if (damage <= 0) return;

        float remainingDamage = damage;

        if (currentArmor > 0)
        {
            float absorbed = Mathf.Min(
                currentArmor,
                remainingDamage
            );

            currentArmor -= absorbed;
            remainingDamage -= absorbed;
        }

        if (remainingDamage > 0 &&
            PlayerHealth.Instance != null)
        {
            PlayerHealth.Instance.TakeDamage(
                remainingDamage
            );
        }
    }

    public void RestoreArmor(float amount)
    {
        currentArmor = Mathf.Clamp(
            currentArmor + amount,
            0,
            maxArmor
        );
    }

    void OnGUI()
    {
        float barWidth = 220f;

        GUI.Box(
            new Rect(15, 215, barWidth, 22),
            ""
        );

        GUI.color = Color.cyan;

        GUI.Box(
            new Rect(
                15,
                215,
                barWidth * (currentArmor / maxArmor),
                22
            ),
            ""
        );

        GUI.color = Color.white;

        GUI.Label(
            new Rect(20, 240, 220, 30),
            "ARMOR: " + Mathf.CeilToInt(currentArmor),
            armorStyle
        );
    }
}
