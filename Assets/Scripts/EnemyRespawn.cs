using UnityEngine;
using System.Collections;

public class EnemyRespawn : MonoBehaviour
{
    public float respawnDelay = 5f;
    public float spawnRadius = 35f;
    public float minSpawnDistance = 15f;

    private bool isRespawning;
    private Vector3 originalPosition;

    private Renderer[] enemyRenderers;
    private Collider[] enemyColliders;

    void Start()
    {
        originalPosition = transform.position;

        enemyRenderers = GetComponentsInChildren<Renderer>();
        enemyColliders = GetComponentsInChildren<Collider>();
    }

    public void Respawn()
    {
        if (isRespawning)
            return;

        StartCoroutine(RespawnRoutine());
    }

    IEnumerator RespawnRoutine()
    {
        isRespawning = true;

        SetEnemyVisible(false);

        yield return new WaitForSeconds(respawnDelay);

        transform.position = GetSpawnPosition();
        SetEnemyVisible(true);

        isRespawning = false;
    }

    void SetEnemyVisible(bool visible)
    {
        foreach (Renderer item in enemyRenderers)
        {
            if (item != null)
                item.enabled = visible;
        }

        foreach (Collider item in enemyColliders)
        {
            if (item != null)
                item.enabled = visible;
        }
    }

    Vector3 GetSpawnPosition()
    {
        Transform player = PlayerHealth.Instance != null
            ? PlayerHealth.Instance.transform
            : null;

        Vector3 playerPosition = player != null
            ? player.position
            : originalPosition;

        for (int i = 0; i < 20; i++)
        {
            Vector2 random = Random.insideUnitCircle * spawnRadius;

            Vector3 position = new Vector3(
                playerPosition.x + random.x,
                originalPosition.y,
                playerPosition.z + random.y
            );

            if (Vector3.Distance(position, playerPosition) >= minSpawnDistance)
                return position;
        }

        return originalPosition;
    }
}
