
using UnityEngine;
using System.Collections;

public class EnemyRespawn : MonoBehaviour
{
    public float respawnDelay = 5f;
    public float spawnRadius = 35f;
    public float minSpawnDistance = 15f;

    private bool isRespawning = false;
    private Vector3 originalPosition;

    void Start()
    {
        originalPosition = transform.position;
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

        gameObject.SetActive(false);

        yield return new WaitForSeconds(respawnDelay);

        transform.position = GetSpawnPosition();

        gameObject.SetActive(true);

        isRespawning = false;
    }

    Vector3 GetSpawnPosition()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        Vector3 playerPosition = player != null
            ? player.transform.position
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
