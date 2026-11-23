using UnityEngine;
using System;

public class BossHealth : MonoBehaviour
{
    public float maxHealth = 1000f;
    public float currentHealth;

    public bool isDead;

    public event Action OnBossDeath;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);

        if (currentHealth <= 0)
            Die();
    }

    void Die()
    {
        if (isDead) return;

        isDead = true;
        OnBossDeath?.Invoke();

        Debug.Log("BOSS DEFEATED!");

        Destroy(gameObject, 2f);
    }
}
