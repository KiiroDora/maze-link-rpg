using UnityEngine;

public class BasePlayerBattleUnit : BaseBattleUnit
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    public override void Die()
    {
        BattleManager.instance.ChangeState(BattleState.LOSE);  // trigger gameover
        BattleMessage.instance.Show("You were defeated...");  // player death message
    }
}
