using System.Collections.Generic;
using UnityEngine;

public class BaseEnemyBattleUnit : BaseBattleUnit
{
    public List<EnemySkillData> enemySkills;  // list of skills this enemy can use
    private GameObject gameObjectInstance;  // gameObject of enemies


    public void SetGameObject(GameObject gameObject)
    {
        gameObjectInstance = gameObject;
    }

    public GameObject GetGameObject()
    {
        return gameObjectInstance;
    }

    public override void Die()
    {
        gameObjectInstance.SetActive(false);  // TODO: replace this with animation later (probably)
        BattleMessage.instance.Show(unitName + " was defeated!");  // enemy death message
        BattleManager.instance.NotifyEnemyDefeated(this);  // Remove enemy from roster in BattleManager
    }

    EnemySkillData ChooseEnemySkill()  // randomly chooses a pattern for now
    {
        if (enemySkills == null || enemySkills.Count == 0)  // safeguard
        {
            return null; 
        }

        int index = Random.Range(0, enemySkills.Count);
        return enemySkills[index];
    }

    public EnemyTurnLogic DecideEnemyAction(BaseBattleUnit player)
    {
        EnemySkillData skill = ChooseEnemySkill();

        return new EnemyTurnLogic(
            skill,  // all enemies do basic attack on player for now
            this,
            player,
            skill.pattern
        );
 
        // TODO: add new enemy action types
    }


    public BaseEnemyBattleUnit(object data)  // for creating a BaseBattleUnit out of the BaseUnit data
    {
        baseData = data;

        if (data is BaseEnemyUnit enemy)  // if the BaseUnit is EnemyUnit
        {
            unitName = enemy.name;
            level = enemy.level;
            maxhp = enemy.maxhp;
            hp = enemy.maxhp;
            str = enemy.str;
            con = enemy.con;
            intel = enemy.intel;
            res = enemy.res;

            enemySkills = enemy.enemySkills;
        }
    }
}
