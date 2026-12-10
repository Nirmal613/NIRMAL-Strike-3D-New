using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float maxHealth = 100f;

    float currentHealth;
    bool isDead;

    public float CurrentHealth => currentHealth;
    public bool IsDead => isDead;

    void Awake()
    {
        maxHealth = Mathf.Max(1f, maxHealth);
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f) return;

        int finalDamage = Mathf.RoundToInt(damage);

        if (WeaponUpgradeSystem.Instance != null)
            finalDamage = WeaponUpgradeSystem.Instance.GetUpgradedDamage(finalDamage);

        currentHealth = Mathf.Max(0f, currentHealth - finalDamage);

        DamagePopup.Show(
            transform.position + Vector3.up * 2f,
            finalDamage
        );

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayHit();

        if (currentHealth <= 0f)
            Die();
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        EnemyLootDrop loot = GetComponent<EnemyLootDrop>();

        if (loot != null)
            loot.DropLoot();

        if (AchievementSystem.Instance != null)
            AchievementSystem.Instance.AddKill();

        if (GameManager.Instance != null)
            GameManager.Instance.RegisterKill();

        if (MissionManager.Instance != null)
            MissionManager.Instance.RegisterKill();

        if (EnemyWaveManager.Instance != null)
            EnemyWaveManager.Instance.EnemyDefeated();

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayKill();

        if (EnemyWaveManager.Instance == null &&
            EnemySpawner.Instance != null)
            EnemySpawner.Instance.RespawnEnemy();

        Destroy(gameObject);
    }

    public void RestoreHealth()
    {
        if (isDead) return;

        currentHealth = maxHealth;
    }
}
