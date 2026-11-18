
using System;
using System.Collections.Generic;
using UnityEngine;

// Spawner entry class representing a single enemy type to be spawned with a weight for random selection.
[System.Serializable]
public class SpawnEntry
{
    public GameObject enemyPrefab;
    public float weight = 1f;
}

// Wave class representing a single wave of enemies to be spawned.
[System.Serializable]
public class Wave
{
    public List<SpawnEntry> spawnEntries;
    public string waveName;
    public int totalEnemies;
    public float spawnInterval = 2f;
}

// Spawner class responsible for spawning enemies in waves along a specified path.
public class Spawner : MonoBehaviour
{
    [SerializeField] private List<Wave> waves;
    [SerializeField] private Path path;
    [SerializeField] private WaveCounter waveCounter;

    private int currentWaveIndex = 0;
    private float spawnTimer;
    private float elapsedTime;
    private int enemiesSpawned;
    private int enemiesRemaining;

    public event Action OnWaveCompleted;
    public event Action OnAllWavesCompleted;

    private Wave currentWave => waves[currentWaveIndex];


    private void Start()
    {
        waveCounter.UpdateWaves(currentWaveIndex + 1, waves.Count);
    }
    private void Update()
    {
        elapsedTime += Time.deltaTime;
        if (elapsedTime < 5f) return; //Adds a 5 second grace period to the start of the level
        if (currentWaveIndex >= waves.Count) return;
        if (enemiesSpawned >= currentWave.totalEnemies) return;

        spawnTimer += Time.deltaTime;
        if (spawnTimer >= currentWave.spawnInterval)
        {
            SpawnEnemy();
            spawnTimer = 0f;
        }
    }

// Spawns a single enemy based on the current wave's spawn entries and initializes it along the path.
    private void SpawnEnemy()
    {
        GameObject enemyPrefab = PickWeightedEnemy(currentWave.spawnEntries);
        if (enemyPrefab == null) return;

        GameObject enemyInstance = Instantiate(enemyPrefab, path.GetPosition(0), Quaternion.identity);
        RobotBase enemyBase = enemyInstance.GetComponent<RobotBase>();
        if (enemyBase != null)
        {
            enemyBase.Initialize(path);
            enemyBase.OnDespawn += HandleEnemyDespawn;
            enemiesRemaining++;
        }

        enemiesSpawned++;
    }

// Picks an enemy prefab from the list of spawn entries based on their weights for random selection.
    private GameObject PickWeightedEnemy(List<SpawnEntry> spawnEntries)
    {
        float totalWeight = 0f;
        foreach (SpawnEntry entry in spawnEntries)
        {
            totalWeight += entry.weight;
        }

        if (totalWeight <= 0f) return null;

        float random = UnityEngine.Random.value * totalWeight;
        float cumulativeWeight = 0f;
        foreach (SpawnEntry entry in spawnEntries)
        {
            cumulativeWeight += entry.weight;
            if (random <= cumulativeWeight)
            {
                return entry.enemyPrefab;
            }
        }

        return spawnEntries[spawnEntries.Count - 1].enemyPrefab; // Fallback in case of rounding errors
    }

// Handles the despawn event of an enemy, updating the count of remaining enemies and checking for wave completion.
    private void HandleEnemyDespawn(RobotBase enemy)
    {
        enemy.OnDespawn -= HandleEnemyDespawn;
        enemiesRemaining--;

        if (enemiesSpawned >= currentWave.totalEnemies && enemiesRemaining <= 0)
        {
            OnWaveCompleted?.Invoke();
            AdvanceToNextWave();
        }
    }

// Advances to the next wave, resetting relevant counters and invoking the completion event if all waves are completed.
    private void AdvanceToNextWave()
    {
        currentWaveIndex++;
        enemiesSpawned = 0;
        enemiesRemaining = 0;
        spawnTimer = 0f;

        if (currentWaveIndex >= waves.Count)
        {
            OnAllWavesCompleted?.Invoke();
        }
        else
        {
            waveCounter.UpdateWaves(currentWaveIndex + 1, waves.Count);
        }
    }
}
