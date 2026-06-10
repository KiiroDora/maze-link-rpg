using System.Collections.Generic;
using UnityEngine;

public class BasePlayerBattleUnit : BaseBattleUnit
{
    public List<SkillData> knownSkills;
    public List<SkillData> equippedSkills;

    public System.Action OnSPChanged;  // methods to be applied when SP changes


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

    public override void Die()
    {
        BattleManager.instance.ChangeState(BattleState.LOSE);  // trigger gameover
        BattleMessage.instance.Show("You were defeated...");  // player death message
    }

    public BasePlayerBattleUnit(object data)  // for creating a BaseBattleUnit out of the BaseUnit data
    {
        baseData = data;

        if (data is PlayerUnitData player)  // if the BaseUnit is PlayerUnit and thus manages data via PlayerUnitData
        {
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
    }

    public PlayerUnitData GetUpdatedPlayerData()
    {
        if (IsPlayer)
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
}
