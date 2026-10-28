using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public string spawnerID;
    public bool canSpawn = true;
    public GameObject enemyPrefab;

    public EnemySpawner instance;


    void Awake()
    {
        instance = this;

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

    public void SpawnEnemy()
    {
        if (canSpawn) 
        {
            GameObject enemy = Instantiate(enemyPrefab, transform.position, transform.rotation);

            enemy.GetComponent<OverworldEnemyBehavior>().spawnerID = spawnerID;
        }
    }
}
