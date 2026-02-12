using UnityEditor;
using UnityEngine;

public class BaseBattleUnit
{
    public BaseUnit baseData;  // BaseUnit data to receive from

    public string unitName;
    public int level;
    public int maxhp, hp, str, con, intel, res;
    public int maxsp, sp;

    public bool isPlayer;  // whether the unit is Player or Enemy
    private GameObject gameObjectInstance;  // gameObject of enemies

    public void SetGameObject(GameObject gameObject)
    {
        gameObjectInstance = gameObject;
    }

    public void TakeDamage(int damage)  // Take damage, if hp drops down to 0 trigger death
    {
        hp -= Mathf.Max(0, damage);
        if (hp <= 0)
        {
            Die();
        }
    }

    public int CalculateDamage(BaseBattleUnit target)
    {
        int damage = Mathf.Max(1, str - target.con);  // substract target def from atk, minimum of 1 damage
        float randomVariation = Random.Range(0.8f, 1.2f);  // random scale for damage variation

        // scale the damage according to level difference and variation and turn it to an integer
        damage = Mathf.CeilToInt(damage * ((1 + (level - 1) * 0.1f) * randomVariation));  

        return damage;
    }

    public void Die()
    {
        if (isPlayer) 
        {
            BattleManager.instance.ChangeState(BattleState.LOSE);  // trigger gameover
            Debug.Log("Knocked out... Game Over!");
        }
        else  // if enemy
        {
            BattleManager.instance.enemyUnits.Remove(this);  // Remove enemy from roster
            gameObjectInstance.SetActive(false);  // TODO: replace this with animation later (probably)
            if (BattleManager.instance.enemyUnits.Count <= 0)
            {
                BattleManager.instance.ChangeState(BattleState.WIN);  // if roster is empty trigger WinBattle via ChangeState
            }
        }
    }

    public BaseBattleUnit(BaseUnit data)  // for creating a BaseBattleUnit out of the BaseUnit data
    {
        baseData = data;

        unitName = data.name;
        level = data.level;
        maxhp = data.maxhp;
        hp = data.maxhp;
        str = data.str;
        con = data.con;
        intel = data.intel;
        res = data.res;

        if (data is PlayerUnit player)  // if the BaseUnit is PlayerUnit
        {
            isPlayer = true;
            maxsp = player.maxsp;
            sp = player.maxsp;
        }
        else if (data is EnemyUnit)  // if the BaseUnit is EnemyUnit
        {
            isPlayer = false;
        }
    }
}
