using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public static EnemySpawner Instance;

    [Min(1)] public int enemyCount = 5;
    [Min(5f)] public float spawnRadius = 40f;
    [Min(0.1f)] public float respawnDelay = 3f;
    public float spawnHeight = 0f;
    public float minimumSpawnDistance = 18f;
    public Transform player;

    int nextEnemyId = 1;
    bool duplicate;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            duplicate = true;
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        if (duplicate) return;

        FindPlayer();

        // Wave manager handles initial enemy spawning when available.
        if (EnemyWaveManager.Instance == null)
        {
            for (int i = 0; i < enemyCount; i++)
                SpawnEnemy();
        }
    }

    void FindPlayer()
    {
        if (player == null && PlayerHealth.Instance != null)
            player = PlayerHealth.Instance.transform;
    }

    Vector3 GetSpawnPosition()
    {
        FindPlayer();

        Vector3 center = player != null
            ? player.position
            : Vector3.zero;

        for (int i = 0; i < 40; i++)
        {
            Vector2 random = Random.insideUnitCircle * spawnRadius;

            if (random.magnitude < minimumSpawnDistance)
                continue;

            Vector3 position = new Vector3(
                center.x + random.x,
                spawnHeight,
                center.z + random.y
            );

            if (player == null ||
                Vector3.Distance(position, player.position) >= minimumSpawnDistance)
                return position;
        }

        return center + Vector3.forward * spawnRadius;
    }

    public void SpawnEnemy()
    {
        if (duplicate) return;

        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded) return;

        SpawnEnemy(GetSpawnPosition());
    }

    public void SpawnEnemy(Vector3 position)
    {
        if (duplicate) return;

        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded) return;

        GameObject enemy = new GameObject(
            "Enemy Soldier " + nextEnemyId++
        );

        enemy.transform.position = position;

        CapsuleCollider capsule = enemy.AddComponent<CapsuleCollider>();
        capsule.center = new Vector3(0f, 1f, 0f);
        capsule.height = 2f;
        capsule.radius = 0.38f;

        enemy.AddComponent<EnemyVisualBuilder>();
        enemy.AddComponent<EnemyHealth>();
        enemy.AddComponent<EnemyLootDrop>();

        EnemyAI ai = enemy.AddComponent<EnemyAI>();

        FindPlayer();
        if (player != null)
            ai.SetTarget(player);
    }

    public void RespawnEnemy()
    {
        if (duplicate) return;

        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded) return;

        StartCoroutine(RespawnRoutine());
    }

    IEnumerator RespawnRoutine()
    {
        yield return new WaitForSeconds(respawnDelay);

        if (GameManager.Instance == null ||
            !GameManager.Instance.gameEnded)
            SpawnEnemy();
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
