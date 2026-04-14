using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public string spawnerID;
    public bool canSpawn = true;
    public GameObject enemyPrefab;
    public Transform enemyContainer;

    void Awake()
    {
        enemyContainer = GameObject.Find("Enemy Spawn Spots").transform;

        if (string.IsNullOrEmpty(spawnerID))
        {
            spawnerID = gameObject.name;
        }
    }

    void Start()
    {
        // only spawn enemies that are still alive
        if (GameManager.instance.defeatedSpawners.Contains(spawnerID))
        {
            return;
        }

        SpawnEnemy();
    }

    void SpawnEnemy()
    {
        if (canSpawn) 
        {
            GameObject enemy = Instantiate(enemyPrefab, transform.position, transform.rotation, enemyContainer);

            enemy.GetComponent<OverworldEnemyBehavior>().spawnerID = spawnerID;
        }
    }
}
