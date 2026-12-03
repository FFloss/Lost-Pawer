
using UnityEngine;
using System.Collections;

[System.Serializable]
public class EnemySpawnType
{
    public string enemyName;
    public GameObject enemyPrefab;

    [Header("Spawn Settings")]
    public float spawnInterval = 3f;
    public int enemiesPerWave = 3;
    public int enemiesIncreasePerWave = 1;

    [Header("Health Settings")]
    public int startingHealth = 100;
    public int healthIncreasePerWave = 10;
}

public class EnemySpawner : MonoBehaviour
{
    public EnemyPath enemyPath;

    [Header("Enemy Types")]
    public EnemySpawnType[] enemyTypes;

    [Header("Wave Settings")]
    public float timeBetweenWaves = 20f;

    private int currentWave = 1;
    private bool spawning = false;

    void Start()
    {
        StartCoroutine(SpawnWaves());
    }

    IEnumerator SpawnWaves()
    {
        while (true)
        {
            spawning = true;

            Debug.Log("Wave " + currentWave + " Started!");

            int remainingSpawners = enemyTypes.Length;

            foreach (EnemySpawnType type in enemyTypes)
            {
                StartCoroutine(SpawnEnemyType(type, () =>
                {
                    remainingSpawners--;
                }));
            }

            while (remainingSpawners > 0)
            {
                yield return null;
            }

            spawning = false;

            Debug.Log("Wave " + currentWave + " Completed!");

            yield return new WaitForSeconds(timeBetweenWaves);

            currentWave++;
        }
    }

    IEnumerator SpawnEnemyType(EnemySpawnType type, System.Action onComplete)
    {
        if (type.enemyPrefab == null)
        {
            onComplete?.Invoke();
            yield break;
        }

        int totalEnemies = type.enemiesPerWave +
            (currentWave - 1) * type.enemiesIncreasePerWave;

        for (int i = 0; i < totalEnemies; i++)
        {
            SpawnEnemy(type);

            yield return new WaitForSeconds(type.spawnInterval);
        }

        onComplete?.Invoke();
    }

    void SpawnEnemy(EnemySpawnType type)
    {
        if (enemyPath == null || enemyPath.points.Length == 0)
            return;

        GameObject enemy = Instantiate(
            type.enemyPrefab,
            enemyPath.points[0].position,
            Quaternion.identity
        );

        int enemyHealth = type.startingHealth +
            (currentWave - 1) * type.healthIncreasePerWave;

        EnemyHealth health = enemy.GetComponent<EnemyHealth>();

        if (health != null)
        {
            health.SetHealth(enemyHealth);
        }

        EnemyMovement movement = enemy.GetComponent<EnemyMovement>();

        if (movement != null)
        {
            movement.Initialize(enemyPath);
        }
    }
}
