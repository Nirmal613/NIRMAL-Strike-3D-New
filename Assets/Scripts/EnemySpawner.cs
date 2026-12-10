
using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public static EnemySpawner Instance;

    [Header("Enemy Settings")]
    [Min(1)] public int enemyCount = 3;
    [Min(5f)] public float spawnRadius = 35f;
    [Min(0.1f)] public float respawnDelay = 2f;

    [Header("Spawn Position")]
    public float spawnHeight = 1f;
    [Min(1f)] public float minimumSpawnDistance = 15f;

    [Header("Spawn Safety")]
    public int maxSpawnAttempts = 30;
    public Transform player;

    private int nextEnemyId = 1;
    private bool isDuplicate = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            isDuplicate = true;
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        if (isDuplicate) return;

        FindPlayer();

        for (int i = 0; i < enemyCount; i++)
        {
            SpawnEnemy();
        }
    }

    void FindPlayer()
    {
        if (player != null) return;

        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;

        if (player == null)
            Debug.LogWarning("EnemySpawner: Player not found.");
    }

    bool TryGetSpawnPosition(out Vector3 position)
    {
        position = Vector3.zero;

        for (int i = 0; i < maxSpawnAttempts; i++)
        {
            Vector2 randomPosition =
                Random.insideUnitCircle * spawnRadius;

            if (randomPosition.magnitude < minimumSpawnDistance)
                continue;

            Vector3 candidate = new Vector3(
                randomPosition.x,
                spawnHeight,
                randomPosition.y
            );

            if (player != null &&
                Vector3.Distance(candidate, player.position)
                < minimumSpawnDistance)
                continue;

            position = candidate;
            return true;
        }

        Debug.LogWarning("Could not find safe spawn position.");
        return false;
    }

    // No-argument method for EnemyWaveManager
    public void SpawnEnemy()
    {
        if (isDuplicate) return;

        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded)
            return;

        FindPlayer();

        Vector3 position;

        if (TryGetSpawnPosition(out position))
            SpawnEnemy(position);
    }

    // Method that spawns enemy at a specific position
    public void SpawnEnemy(Vector3 position)
    {
        if (isDuplicate) return;

        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded)
            return;

        GameObject enemy = GameObject.CreatePrimitive(
            PrimitiveType.Capsule
        );

        enemy.name = "Enemy Soldier " + nextEnemyId++;

        enemy.transform.position = position;
        enemy.transform.localScale = Vector3.one;

        Renderer enemyRenderer =
            enemy.GetComponent<Renderer>();

        if (enemyRenderer != null)
        {
            enemyRenderer.material.color =
                new Color(0.65f, 0.12f, 0.12f);
        }

        enemy.AddComponent<EnemyHealth>();
        enemy.AddComponent<EnemyAI>();

        Debug.Log("ENEMY SPAWNED: " + enemy.name);
    }

    public void RespawnEnemy()
    {
        if (isDuplicate) return;

        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded)
            return;

        StartCoroutine(RespawnAfterDelay());
    }

    IEnumerator RespawnAfterDelay()
    {
        yield return new WaitForSeconds(respawnDelay);

        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded)
            yield break;

        SpawnEnemy();
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
