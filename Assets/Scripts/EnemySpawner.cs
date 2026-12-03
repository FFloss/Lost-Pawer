
using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public EnemyPath enemyPath;

    public float spawnInterval = 3f;
    public int maxEnemies = 10;

    [Header("Enemy Health Scaling")]
    public int startingEnemyHealth = 100;
    public int healthIncreasePerWave = 10;

    private int spawnedEnemies = 0;
    private int currentEnemyHealth;
    private int currentWave = 1;

    void Start()
    {
        currentEnemyHealth = startingEnemyHealth;
        StartCoroutine(SpawnEnemies());
    }

    IEnumerator SpawnEnemies()
    {
        while (true)
        {
            if (spawnedEnemies < maxEnemies)
            {
                SpawnEnemy();
                spawnedEnemies++;

                yield return new WaitForSeconds(spawnInterval);
            }
            else
            {
                Debug.Log("Wave " + currentWave + " Completed!");

                yield return new WaitForSeconds(20f);

                // Prepare next wave
                spawnedEnemies = 0;
                maxEnemies++;
                currentWave++;

                // Increase enemy HP by 10
                currentEnemyHealth += healthIncreasePerWave;

                Debug.Log("Wave " + currentWave +
                          " Enemy HP: " + currentEnemyHealth);
            }
        }
    }

    void SpawnEnemy()
    {
        if (enemyPrefab == null || enemyPath == null ||
            enemyPath.points.Length == 0)
            return;

        GameObject enemy = Instantiate(
            enemyPrefab,
            enemyPath.points[0].position,
            Quaternion.identity
        );

        // Set enemy health for this wave
        EnemyHealth health = enemy.GetComponent<EnemyHealth>();

        if (health != null)
        {
            health.SetHealth(currentEnemyHealth);
        }

        EnemyMovement movement =
            enemy.GetComponent<EnemyMovement>();

        if (movement != null)
        {
            movement.Initialize(enemyPath);
        }
    }
}
