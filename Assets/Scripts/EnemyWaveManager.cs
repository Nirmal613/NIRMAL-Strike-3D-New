using UnityEngine;
using System.Collections;

public class EnemyWaveManager : MonoBehaviour
{
    public static EnemyWaveManager Instance;

    [Header("Wave Settings")]
    public int currentWave = 1;
    public int enemiesPerWave = 3;
    public int enemiesToDefeat;
    public float timeBetweenWaves = 5f;

    private bool waveActive;
    private bool waitingForNextWave;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        StartNextWave();
    }

    public void StartNextWave()
    {
        if (waveActive || waitingForNextWave)
            return;

        StartCoroutine(WaveRoutine());
    }

    IEnumerator WaveRoutine()
    {
        waitingForNextWave = true;

        // First wave appears immediately after PLAY; later waves keep their delay.
        if (currentWave > 1)
            yield return new WaitForSeconds(timeBetweenWaves);

        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded)
        {
            waitingForNextWave = false;
            yield break;
        }

        enemiesToDefeat =
            enemiesPerWave + (currentWave - 1) * 2;

        waveActive = true;
        waitingForNextWave = false;

        Debug.Log("WAVE " + currentWave + " STARTED!");

        for (int i = 0; i < enemiesToDefeat; i++)
        {
            if (EnemySpawner.Instance != null)
                EnemySpawner.Instance.SpawnEnemy();
        }

        if (EnemySpawner.Instance == null)
        {
            waveActive = false;
            Debug.LogWarning("ENEMY SPAWNER NOT FOUND!");
        }
    }

    public void EnemyDefeated()
    {
        if (!waveActive)
            return;

        enemiesToDefeat--;

        if (enemiesToDefeat <= 0)
        {
            waveActive = false;
            currentWave++;

            Debug.Log("WAVE COMPLETED!");

            StartNextWave();
        }
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
