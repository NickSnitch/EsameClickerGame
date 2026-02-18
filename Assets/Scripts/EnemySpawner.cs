using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Config")]
    public GameObject enemyPrefab;
    public GameObject enemyQuickPrefab;
    public GameObject enemyStrongPrefab;
    public Transform[] spawnPoints;
    public float spawningInterval = 2.0f;
    public int spawnOccurrenceLevelUp = 10;
    public float difficultyMultiplier = 0.9f;

    private int lvlUpCounter;
    private float timer;

    private void Awake()
    {
        lvlUpCounter = spawnOccurrenceLevelUp;
    }
    
    private void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            SpawnEnemy();
            timer = spawningInterval;
            
            lvlUpCounter--;
            if (lvlUpCounter <= 0)
            {
                lvlUpCounter = spawnOccurrenceLevelUp;
                spawningInterval = spawningInterval * difficultyMultiplier;
            }
        }
    }

    private void SpawnEnemy()
    {
        int randomIndex = Random.Range(0, spawnPoints.Length);
        Transform spawnPoint = spawnPoints[randomIndex];

        GameObject prefabToSpawn = enemyPrefab;
        int roll = Random.Range(0, 10); // 0-9
        if (roll == 8 && enemyQuickPrefab != null) prefabToSpawn = enemyQuickPrefab;
        else if (roll == 9 && enemyStrongPrefab != null) prefabToSpawn = enemyStrongPrefab;

        if (prefabToSpawn != null)
        {
            Instantiate(prefabToSpawn, spawnPoint.position, Quaternion.identity, transform);
        }
    }
}



