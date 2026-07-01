using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public string spawnerID;
    public bool canSpawn = true;
    public GameObject enemyPrefab;
    public GameObject shadowPrefab;
    public Transform enemyContainer;

    public EnemySpawner instance;

    void Awake()
    {
        instance = this;

        enemyContainer = GameObject.Find("Enemies").transform;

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
            GameObject enemy = Instantiate(enemyPrefab, transform.position, transform.rotation, enemyContainer);
            GameObject shadow = Instantiate(shadowPrefab, transform.position, transform.rotation, enemyContainer);

            enemy.GetComponent<OverworldEnemyBehavior>().spawnerID = spawnerID;
            shadow.GetComponent<BlobShadow>().target = enemy.transform;
        }
    }
}
