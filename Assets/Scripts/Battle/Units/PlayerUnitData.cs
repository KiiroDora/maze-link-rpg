using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerUnitData
{
    public string name;
    public int level;
    public int maxhp, hp, maxsp, sp, str, con, intel, res;
    public List<SkillData> knownSkills;
    public List<SkillData> equippedSkills;
    public int maxEquippableSkills;

    public PlayerUnitData(ScriptablePlayerUnit playerData)
    {
        name = playerData.unitName;

        level = playerData.level;
        maxhp = playerData.maxhp;
        hp = playerData.maxhp;
        maxsp = playerData.maxsp;
        sp = playerData.sp;
        str = playerData.str;
        con = playerData.con;
        intel = playerData.intel;
        res = playerData.res;
        
        knownSkills = new List<SkillData>(playerData.knownSkills);
        equippedSkills = new List<SkillData>(playerData.equippedSkills);
        maxEquippableSkills = playerData.maxEquippableSkills;
    }

    public PlayerUnitData()
    {
    }

    public PlayerUnitData(BattleManager.PlayerBattleSaveData playerData)
    {
        name = playerData.name;

        level = playerData.level;
        maxhp = playerData.maxhp;
        hp = playerData.maxhp;
        maxsp = playerData.maxsp;
        sp = playerData.sp;
        str = playerData.str;
        con = playerData.con;
        intel = playerData.intel;
        res = playerData.res;
        
        knownSkills = new List<SkillData>(playerData.knownSkills);
        equippedSkills = new List<SkillData>(playerData.equippedSkills);
        maxEquippableSkills = playerData.maxEquippableSkills;
    }

    public PlayerUnitData(GameManager.PlayerSaveData playerData)
    {
        name = playerData.name;

        level = playerData.level;
        maxhp = playerData.maxhp;
        hp = playerData.maxhp;
        maxsp = playerData.maxsp;
        sp = playerData.sp;
        str = playerData.str;
        con = playerData.con;
        intel = playerData.intel;
        res = playerData.res;
        
        knownSkills = new List<SkillData>(playerData.knownSkills);
        equippedSkills = new List<SkillData>(playerData.equippedSkills);
        maxEquippableSkills = playerData.maxEquippableSkills;
    }

    public virtual void TakeDamage(int damage) 
    {
        hp -= Mathf.Max(0, damage);
        hp = Mathf.Max(0, hp);  // limit the hp value to prevent negative hp
    }

    public virtual void HealDamage(int amount) 
    {
        hp += Mathf.Max(0, amount);
        hp = Mathf.Min(hp, maxhp); 
    }

    public virtual void RestoreAll()
    {
        hp = maxhp;
        // TODO: recover all status conditions etc. when they are implemented
    }
}
