
using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public static EnemySpawner Instance;

    [Header("Enemy Settings")]
    public int enemyCount = 3;
    public float spawnRadius = 35f;
    public float respawnDelay = 2f;

    [Header("Spawn Position")]
    public float spawnHeight = 1f;
    public float minimumSpawnDistance = 15f;

    private int nextEnemyId = 1;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        for (int i = 0; i < enemyCount; i++)
        {
            Vector3 position;

            if (i == 0)
                position = new Vector3(0f, spawnHeight, 25f);
            else if (i == 1)
                position = new Vector3(15f, spawnHeight, 30f);
            else
                position = new Vector3(-15f, spawnHeight, 35f);

            SpawnEnemy(position);
        }
    }

    void SpawnEnemy(Vector3 position)
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded)
            return;

        GameObject enemy = GameObject.CreatePrimitive(
            PrimitiveType.Capsule
        );

        enemy.name = "Enemy Soldier " + nextEnemyId++;

        enemy.transform.position = position;
        enemy.transform.localScale = new Vector3(1f, 1f, 1f);

        Renderer enemyRenderer = enemy.GetComponent<Renderer>();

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

        Vector2 randomPosition;

        do
        {
            randomPosition = Random.insideUnitCircle * spawnRadius;
        }
        while (randomPosition.magnitude < minimumSpawnDistance);

        Vector3 position = new Vector3(
            randomPosition.x,
            spawnHeight,
            randomPosition.y
        );

        SpawnEnemy(position);
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
