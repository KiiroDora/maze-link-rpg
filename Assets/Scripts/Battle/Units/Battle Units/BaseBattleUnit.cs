using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class BaseBattleUnit
{
    public object baseData;  // BaseUnit data to receive from

    public string unitName;
    public int level;
    public int maxhp, hp, str, con, intel, res;
    public int maxsp, sp;

    public System.Action OnHPChanged;  // event for when hp changes, mostly for HUD updates
    public System.Action OnSPChanged;  // ditto for sp

    public bool isPlayer;  // whether the unit is Player or Enemy
    private GameObject gameObjectInstance;  // gameObject of enemies

    public List<EnemySkillData> enemySkills;  // list of skills this enemy can use
    public List<SkillData> knownSkills;
    public List<SkillData> equippedSkills;


    public void SetGameObject(GameObject gameObject)
    {
        gameObjectInstance = gameObject;
    }

    public GameObject GetGameObject()
    {
        return gameObjectInstance;
    }

    public void TakeDamage(int damage)  // Take damage, if hp drops down to 0 trigger death
    {
        hp -= Mathf.Max(0, damage);
        hp = Mathf.Max(0, hp);  // limit the hp value to prevent negative hp

        OnHPChanged?.Invoke();  // invoke the event when hp changes

        if (hp <= 0 && isPlayer)
        {
            Die();
        }
    }

    public void HealDamage(int amount)  // Take damage, if hp drops down to 0 trigger death
    {
        hp += Mathf.Max(0, amount);
        hp = Mathf.Min(hp, maxhp); 

        OnHPChanged?.Invoke();  // invoke the event when hp changes
    }

    public void ConsumeSP(int amount)
    {
        sp -= amount;
        sp = Mathf.Max(0, sp);

        OnSPChanged?.Invoke();  // invoke the event when sp changes
    }

    public void GainSP(int amount)
    {
        sp += amount;
        sp = Mathf.Min(sp, maxsp);

        OnSPChanged?.Invoke(); 
    }

    public int CalculateDamageMultiplier(BaseBattleUnit target)
    {
        int damageMultiplier = Mathf.Max(0, str / target.con);  // derive multiplier from attack / defense
        return damageMultiplier;
    }

    public void Die()
    {
        if (isPlayer) 
        {
            BattleManager.instance.ChangeState(BattleState.LOSE);  // trigger gameover
            BattleMessage.instance.Show("You were defeated...");  // player death message
        }
        else  // if enemy
        {
            gameObjectInstance.SetActive(false);  // TODO: replace this with animation later (probably)
            BattleMessage.instance.Show(unitName + " was defeated!");  // enemy death message
            BattleManager.instance.NotifyEnemyDefeated(this);  // Remove enemy from roster in BattleManager
        }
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

    public PlayerUnitData GetUpdatedPlayerData()
    {
        if (isPlayer)
        {
            PlayerUnitData data = new()
            {
                name = unitName,

                level = level,
                maxhp = maxhp,
                hp = hp,
                str = str,
                con = con,
                intel = intel,
                res = res,
                maxsp = maxsp,
                sp = 0,
                
                knownSkills = knownSkills,
                equippedSkills = equippedSkills,
                maxEquippableSkills = GameManager.instance.playerData.maxEquippableSkills
            };

            return data;
        }
        else
        {
            Debug.Log("Not a player.");
            return null;
        }
    }

    public BaseBattleUnit(object data)  // for creating a BaseBattleUnit out of the BaseUnit data
    {
        baseData = data;

        if (data is PlayerUnitData player)  // if the BaseUnit is PlayerUnit and thus manages data via PlayerUnitData
        {
            isPlayer = true;

            unitName = player.name;
            level = player.level;
            maxhp = player.maxhp;
            hp = player.hp;
            str = player.str;
            con = player.con;
            intel = player.intel;
            res = player.res;
            maxsp = player.maxsp;
            sp = 5;

            knownSkills = player.knownSkills;
            equippedSkills = player.equippedSkills;
        }
        else if (data is BaseEnemyUnit enemy)  // if the BaseUnit is EnemyUnit
        {
            isPlayer = false;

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
