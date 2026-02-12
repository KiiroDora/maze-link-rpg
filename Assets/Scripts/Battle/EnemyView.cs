using UnityEngine;

public class EnemyView : MonoBehaviour
{
    private BaseBattleUnit enemyUnit;

    public void Initialize(BaseBattleUnit unit)  // binds BattleUnit instance to the EnemyView and EnemyView to gameobject
    {
        enemyUnit = unit;
        unit.SetGameObject(gameObject);
    }

    void OnMouseDown()  // when clicked on 
    {
        if (BattleManager.instance.playerPhaseState == PlayerPhaseState.TARGET)
        {
            BattleManager.instance.OnTargetSelected(enemyUnit);
        }
    }

    void OnMouseEnter()
    {
        // TODO: enemy has target image on it
    }

    void OnMouseExit()
    {
        // TODO: the target image is set inactive
    }
}
