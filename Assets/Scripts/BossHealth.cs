using UnityEngine;
using System;

public class BossHealth : MonoBehaviour
{
    public float maxHealth = 1000f;
    public float currentHealth;

    public bool isDead;

    public event Action OnBossDeath;

    void Awake()
    {
        maxHealth = Mathf.Max(1f, maxHealth);
        currentHealth = maxHealth;
        isDead = false;
    }

    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f)
            return;

        currentHealth = Mathf.Max(0f, currentHealth - damage);

        DamagePopup.Show(
            transform.position + Vector3.up * 2f,
            damage
        );

        if (currentHealth <= 0f)
            Die();
    }

    public float HealthPercentage
    {
        get { return currentHealth / maxHealth; }
    }

    void Die()
    {
        if (isDead)
            return;

        isDead = true;

        OnBossDeath?.Invoke();

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayKill();

        if (CurrencySystem.Instance != null)
            CurrencySystem.Instance.AddCoins(500);

        if (GameManager.Instance != null)
            GameManager.Instance.RegisterKill();

        if (MissionManager.Instance != null)
            MissionManager.Instance.RegisterKill();

        Debug.Log("BOSS DEFEATED!");

        Destroy(gameObject, 2f);
    }
}
