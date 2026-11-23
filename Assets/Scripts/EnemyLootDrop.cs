using UnityEngine;

public class EnemyLootDrop : MonoBehaviour
{
    [Header("Loot Settings")]
    [Range(0f, 1f)]
    public float dropChance = 0.35f;

    public GameObject healthPickupPrefab;
    public GameObject grenadePickupPrefab;

    [Range(0f, 1f)]
    public float healthDropChance = 0.7f;

    public float spawnHeight = 0.5f;

    public void DropLoot()
    {
        if (Random.value > dropChance)
            return;

        GameObject selectedPrefab =
            Random.value <= healthDropChance
            ? healthPickupPrefab
            : grenadePickupPrefab;

        if (selectedPrefab == null)
            return;

        Vector3 spawnPosition =
            transform.position + Vector3.up * spawnHeight;

        Instantiate(
            selectedPrefab,
            spawnPosition,
            Quaternion.identity
        );
    }
}
