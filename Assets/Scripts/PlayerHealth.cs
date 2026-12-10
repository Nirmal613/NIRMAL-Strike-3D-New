using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth Instance { get; private set; }

    public float maxHealth = 100f;
    public float currentHealth = 100f;

    private bool isDead;

    public bool IsDead => isDead;

    public float HealthPercentage =>
        maxHealth > 0f ? Mathf.Clamp01(currentHealth / maxHealth) : 0f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
        maxHealth = Mathf.Max(1f, maxHealth);
        currentHealth = maxHealth;
        isDead = false;
    }

    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f) return;

        float remainingDamage = damage;

        if (ArmorSystem.Instance != null)
            remainingDamage = ArmorSystem.Instance.AbsorbDamage(damage);

        if (remainingDamage > 0f)
            TakeDamageDirect(remainingDamage);

        if (PlayerDamageEffect.Instance != null)
            PlayerDamageEffect.Instance.ShowDamageEffect();

        if (GameSettings.Instance != null)
            GameSettings.Instance.Vibrate();
    }

    public void TakeDamageDirect(float damage)
    {
        if (isDead || damage <= 0f) return;

        currentHealth = Mathf.Max(0f, currentHealth - damage);

        if (currentHealth <= 0f)
            Die();
    }

    void Die()
    {
        if (isDead) return;

        isDead = true;
        Debug.Log("PLAYER DIED!");

        if (GameManager.Instance != null)
            GameManager.Instance.EndGame(false);
    }

    public void Heal(float amount)
    {
        if (isDead || amount <= 0f) return;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
    }

    public void RestoreFullHealth()
    {
        if (isDead) return;

        currentHealth = maxHealth;
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
