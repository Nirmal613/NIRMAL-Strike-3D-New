
using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public static EnemySpawner Instance;

    [Header("Enemy Settings")]
    [Min(1)] public int enemyCount = 5;
    [Min(5f)] public float spawnRadius = 40f;
    [Min(0.1f)] public float respawnDelay = 2.5f;

    [Header("Spawn Position")]
    public float spawnHeight = 0f;
    [Min(1f)] public float minimumSpawnDistance = 18f;

    [Header("Spawn Safety")]
    public int maxSpawnAttempts = 40;
    public Transform player;

    private int nextEnemyId = 1;
    private bool isDuplicate;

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
        if (isDuplicate)
            return;

        FindPlayer();

        for (int i = 0; i < enemyCount; i++)
            SpawnEnemy();
    }

    void FindPlayer()
    {
        if (player != null)
            return;

        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;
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

        return false;
    }

    public void SpawnEnemy()
    {
        if (isDuplicate)
            return;

        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded)
            return;

        FindPlayer();

        Vector3 position;

        if (TryGetSpawnPosition(out position))
            SpawnEnemy(position);
    }

    public void SpawnEnemy(Vector3 position)
    {
        if (isDuplicate)
            return;

        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded)
            return;

        GameObject enemy = new GameObject(
            "Enemy Soldier " + nextEnemyId++
        );

        enemy.transform.position = position;

        CapsuleCollider capsule =
            enemy.AddComponent<CapsuleCollider>();

        capsule.center = new Vector3(0, 1f, 0);
        capsule.height = 2f;
        capsule.radius = 0.38f;

        enemy.AddComponent<EnemyVisualBuilder>();
        enemy.AddComponent<EnemyHealth>();

        EnemyAI ai = enemy.AddComponent<EnemyAI>();

        if (player != null)
            ai.SetTarget(player);

        Debug.Log("SOLDIER SPAWNED: " + enemy.name);
    }

    public void RespawnEnemy()
    {
        if (isDuplicate)
            return;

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
