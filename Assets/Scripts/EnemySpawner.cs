
using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public static EnemySpawner Instance;

    [Min(1)] public int enemyCount = 5;
    [Min(5f)] public float spawnRadius = 40f;
    [Min(0.1f)] public float respawnDelay = 3f;
    public float spawnHeight = 0.1f;
    public float minimumSpawnDistance = 18f;
    public Transform player;

    private int nextEnemyId = 1;
    private bool duplicate;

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

    bool IsSafePosition(Vector3 position)
    {
        Vector3 lower = position + Vector3.up * 0.75f;
        Vector3 upper = position + Vector3.up * 1.65f;

        return !Physics.CheckCapsule(
            lower,
            upper,
            0.35f,
            ~0,
            QueryTriggerInteraction.Ignore
        );
    }

    Vector3 GetSpawnPosition()
    {
        FindPlayer();

        Vector3 center = player != null
            ? player.position
            : Vector3.zero;

        for (int i = 0; i < 100; i++)
        {
            Vector3 candidate;

            // Enemies spawn on the open road corridors.
            if (Random.value < 0.7f)
            {
                float direction = Random.value < 0.5f ? -1f : 1f;

                float distance = Random.Range(
                    minimumSpawnDistance,
                    spawnRadius
                );

                candidate = new Vector3(
                    Random.Range(-2.5f, 2.5f),
                    spawnHeight,
                    Mathf.Clamp(
                        center.z + direction * distance,
                        -44f,
                        44f
                    )
                );
            }
            else
            {
                float direction = Random.value < 0.5f ? -1f : 1f;

                float distance = Random.Range(
                    minimumSpawnDistance,
                    spawnRadius
                );

                candidate = new Vector3(
                    Mathf.Clamp(
                        center.x + direction * distance,
                        -44f,
                        44f
                    ),
                    spawnHeight,
                    Random.Range(-2.5f, 2.5f)
                );
            }

            if (Vector3.Distance(candidate, center) <
                minimumSpawnDistance)
                continue;

            if (IsSafePosition(candidate))
                return candidate;
        }

        // Safe fallback positions along the main road.
        for (int i = 0; i < 10; i++)
        {
            Vector3 fallback = new Vector3(
                0f,
                spawnHeight,
                Mathf.Clamp(center.z + 25f + i * 2f, -44f, 44f)
            );

            if (Vector3.Distance(fallback, center) >=
                minimumSpawnDistance &&
                IsSafePosition(fallback))
                return fallback;
        }

        Debug.LogWarning("EnemySpawner: No safe spawn position found.");
        return Vector3.zero;
    }

    public void SpawnEnemy()
    {
        if (duplicate) return;

        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded)
            return;

        Vector3 position = GetSpawnPosition();

        if (position == Vector3.zero)
        {
            Debug.LogWarning("Enemy spawn skipped: unsafe location.");
            return;
        }

        SpawnEnemy(position);
    }

    public void SpawnEnemy(Vector3 position)
    {
        if (duplicate) return;

        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded)
            return;

        if (!IsSafePosition(position))
            position = GetSpawnPosition();

        if (position == Vector3.zero)
            return;

        GameObject enemy = new GameObject(
            "Enemy Soldier " + nextEnemyId++
        );

        enemy.transform.position = position;

        CapsuleCollider capsule =
            enemy.AddComponent<CapsuleCollider>();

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
            GameManager.Instance.gameEnded)
            return;

        StartCoroutine(RespawnRoutine());
    }

    IEnumerator RespawnRoutine()
    {
        yield return new WaitForSeconds(respawnDelay);

        if (GameManager.Instance == null ||
            !GameManager.Instance.gameEnded)
        {
            SpawnEnemy();
        }
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
