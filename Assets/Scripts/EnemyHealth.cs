
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health")]
    public float maxHealth = 100f;

    [Header("Optional Health Bar")]
    public Slider healthBar;

    private float currentHealth;
    private bool isDead = false;

    public float CurrentHealth
    {
        get { return currentHealth; }
    }

    public bool IsDead
    {
        get { return isDead; }
    }

    void Start()
    {
        maxHealth = Mathf.Max(1f, maxHealth);
        currentHealth = maxHealth;

        UpdateHealthBar();
    }

    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f)
            return;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayHit();

        currentHealth = Mathf.Max(
            0f,
            currentHealth - damage
        );

        UpdateHealthBar();

        Debug.Log(
            gameObject.name +
            " HEALTH: " + currentHealth +
            "/" + maxHealth
        );

        if (currentHealth <= 0f)
            Die();
    }

    void UpdateHealthBar()
    {
        if (healthBar == null)
            return;

        healthBar.maxValue = maxHealth;
        healthBar.value = currentHealth;
    }

    void Die()
    {
        if (isDead)
            return;

        isDead = true;

        Debug.Log("ENEMY ELIMINATED: " + gameObject.name);

        if (GameManager.Instance != null)
            GameManager.Instance.RegisterKill();

        if (MissionManager.Instance != null)
            MissionManager.Instance.RegisterKill();

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayKill();

        if (EnemySpawner.Instance != null)
            EnemySpawner.Instance.RespawnEnemy();

        Destroy(gameObject);
    }

    public void RestoreHealth()
    {
        if (isDead)
            return;

        currentHealth = maxHealth;
        UpdateHealthBar();
    }
}
