using UnityEngine;
using System.Collections;

public class EnemyWaveManager : MonoBehaviour
{
    public static EnemyWaveManager Instance;

    public int currentWave = 1;
    public int enemiesPerWave = 3;
    public int enemiesToDefeat;
    public float timeBetweenWaves = 5f;

    private bool waveActive = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        StartNextWave();
    }

    public void StartNextWave()
    {
        if (waveActive)
            return;

        StartCoroutine(WaveRoutine());
    }

    IEnumerator WaveRoutine()
    {
        waveActive = true;

        yield return new WaitForSeconds(timeBetweenWaves);

        enemiesToDefeat = enemiesPerWave + (currentWave - 1) * 2;

        for (int i = 0; i < enemiesToDefeat; i++)
        {
            if (EnemySpawner.Instance != null)
                EnemySpawner.Instance.SpawnEnemy();
        }

        waveActive = false;
    }

    public void EnemyDefeated()
    {
        enemiesToDefeat--;

        if (enemiesToDefeat <= 0)
        {
            currentWave++;

            StartNextWave();
        }
    }
}
