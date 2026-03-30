using System.Collections.Generic;
using UnityEngine;

public class HUD_Manager : MonoBehaviour
{
    public static HUD_Manager instance;

    public PlayerHUD playerHUD;
    public EnemyHUD enemyHUDPrefab;
    public Transform enemyHUDContainer;

    public static Camera mainCamera;

    private Dictionary<BaseBattleUnit, EnemyHUD> enemyHUDMap = new();


    void Awake()
    {
        if (instance != null && instance != this)  // singleton
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }

        mainCamera = Camera.main;
    }

    public void InitializePlayer(BaseBattleUnit player)  // calls playerHUD's initialize method
    {
        playerHUD.Initialize(player);
    }

    public void AddEnemy(BaseBattleUnit enemy)  // creates a new enemyHUD, calls its initialize method and adds it to the map
    {
        EnemyHUD hud = Instantiate(enemyHUDPrefab, enemyHUDContainer);
        hud.Initialize(enemy, enemy.GetGameObject().transform);
        enemyHUDMap.Add(enemy, hud);
    }

    public void RemoveEnemy(BaseBattleUnit enemy)  // removes an enemy from the map and destroys the hud
    {
        if (enemyHUDMap.TryGetValue(enemy, out EnemyHUD hud))
        {
            Destroy(hud.gameObject);
            enemyHUDMap.Remove(enemy);
        }
    }
}
