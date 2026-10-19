using System.Collections.Generic;
using System.Linq;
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

        List<BaseBattleUnit> targets = new();  // set targets
        switch (skill.targetType)
        {
            case SkillTargetType.SINGLE_TARGET:
                BaseBattleUnit target;
                if (skill.skillType == SkillType.HEAL)
                {
                    // TODO: this is probably resource heavy. find another way to do this if performance suffers
                    // choose the enemy with the lowest hp to heal
                    int minHP = (from enemy in BattleManager.instance.enemyUnits select enemy).Min(e => e.hp);
                    target = BattleManager.instance.enemyUnits.Find(e => e.hp == minHP);
                
                    if (target == null)  // if target wasn't found, default to healing self
                    {
                        target = this;
                    }
                }
                else
                {
                    target = player;
                }

                targets.Add(target);
                break;

            case SkillTargetType.ALL_TARGETS:
                if (skill.skillType == SkillType.HEAL)
                {
                    targets.AddRange(BattleManager.instance.enemyUnits);
                }
                else
                {
                    targets.Add(player);
                }
                break;

            case SkillTargetType.SELF:
                targets.Add(this);
                break;
        }

        return new EnemyTurnLogic(
            skill,
            this,
            targets,
            skill.pattern
        );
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
