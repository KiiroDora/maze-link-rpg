using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUD_Manager : MonoBehaviour
{
    public static HUD_Manager instance;

    public PlayerHUD playerHUD;
    public EnemyHUD enemyHUDPrefab;
    public Transform enemyHUDContainer;

    public GameObject floatingTextPrefab;
    public Transform floatingTextContainer;

    public TargetUI targetUIPrefab;
    public Transform targetUIContainer;
    private Dictionary<BaseBattleUnit, TargetUI> targetUIMap = new();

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

    public void AddTargetUI(BaseBattleUnit enemy)
    {
        TargetUI ui = Instantiate(targetUIPrefab, targetUIContainer);
        EnemyView view = enemy.GetGameObject().GetComponent<EnemyView>();
        ui.Initialize(enemy, view.GetTargetAnchor());
        targetUIMap.Add(enemy, ui);
    }

    public TargetUI GetTargetUI(BaseBattleUnit enemy)
    {
        targetUIMap.TryGetValue(enemy, out TargetUI ui);
        return ui;
    }

    public void RemoveTargetUI(BaseBattleUnit enemy)
    {
        if (targetUIMap.TryGetValue(enemy, out TargetUI ui))
        {
            Destroy(ui.gameObject);
            targetUIMap.Remove(enemy);
        }
    }

    public void SpawnDamageText(BaseBattleUnit target, int value, bool isMiss = false, bool isHeal = false)
    {
        GameObject obj = Instantiate(floatingTextPrefab, floatingTextContainer);

        Vector3 screenPos;
        if (target.isPlayer)
        {
            screenPos = playerHUD.hpText.transform.position;    
        }
        else 
        {
            screenPos = mainCamera.WorldToScreenPoint(target.GetGameObject().transform.position);
        }

        obj.transform.position = screenPos;

        var text = obj.GetComponent<FloatingText>();

        if (isMiss) 
        {
            if (target.isPlayer)
            {
                text.Initialize("GUARD", isMiss:true);
            }
            else 
            {
                text.Initialize("MISS", isMiss:true);
            }
        }
        else 
        {
            text.Initialize(value.ToString(), isHeal); 
        }
    }
}
