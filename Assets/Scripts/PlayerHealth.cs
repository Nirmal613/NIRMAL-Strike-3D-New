
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth Instance { get; private set; }

    [Header("Player Health")]
    public float maxHealth = 100f;
    public float currentHealth = 100f;

    private bool isDead;

    public bool IsDead => isDead;

    public float HealthPercentage =>
        maxHealth > 0f
            ? Mathf.Clamp01(currentHealth / maxHealth)
            : 0f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        maxHealth = Mathf.Max(1f, maxHealth);
        currentHealth = maxHealth;
        isDead = false;

        Debug.Log("PLAYER HEALTH: " + currentHealth);
    }

    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f)
            return;

        currentHealth = Mathf.Max(0f, currentHealth - damage);

        Debug.Log("PLAYER HEALTH: " + currentHealth + "/" + maxHealth);

        if (currentHealth <= 0f)
            Die();
    }

    void Die()
    {
        if (isDead)
            return;

        isDead = true;
        Debug.Log("PLAYER DIED!");

        if (GameManager.Instance != null)
            GameManager.Instance.EndGame(false);
        else
            Debug.LogError("GameManager not found!");
    }

    public void Heal(float amount)
    {
        if (isDead || amount <= 0f)
            return;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        Debug.Log("PLAYER HEALED: " + currentHealth);
    }

    public void RestoreFullHealth()
    {
        if (isDead)
            return;

        currentHealth = maxHealth;
        Debug.Log("PLAYER FULL HEALTH RESTORED");
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
