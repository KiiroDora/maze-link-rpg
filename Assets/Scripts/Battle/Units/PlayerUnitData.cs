using System;
using System.Collections.Generic;
using Unity.VisualScripting;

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
}
