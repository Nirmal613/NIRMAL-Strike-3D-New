using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    public float healAmount = 30f;
    public float pickupRange = 3f;

    private bool collected = false;

    void Update()
    {
        if (collected) return;

        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player == null) return;

        float distance = Vector3.Distance(
            transform.position,
            player.transform.position
        );

        if (distance <= pickupRange &&
            Input.GetKeyDown(KeyCode.E))
        {
            CollectHealth();
        }
    }

    void CollectHealth()
    {
        if (PlayerHealth.Instance == null)
            return;

        if (PlayerHealth.Instance.currentHealth >=
            PlayerHealth.Instance.maxHealth)
            return;

        PlayerHealth.Instance.Heal(healAmount);

        collected = true;

        Debug.Log("Health Kit Collected!");

        Destroy(gameObject);
    }
}
