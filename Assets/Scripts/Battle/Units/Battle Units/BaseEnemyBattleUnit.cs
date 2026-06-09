using UnityEngine;

public class BaseEnemyBattleUnit : BaseBattleUnit
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    public override void Die()
    {
        gameObjectInstance.SetActive(false);  // TODO: replace this with animation later (probably)
        BattleMessage.instance.Show(unitName + " was defeated!");  // enemy death message
        BattleManager.instance.NotifyEnemyDefeated(this);  // Remove enemy from roster in BattleManager
    }
}
