using System;
using System.Collections.Generic;

public class PlayerUnitData
{
    public string name;
    public int level;
    public int maxhp, hp, maxsp, sp, str, con, intel, res;
    public List<SkillData> knownSkills;
    public List<SkillData> equippedSkills;

    public PlayerUnitData(ScriptablePlayerUnit playerData)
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
        
        knownSkills = playerData.knownSkills;
        equippedSkills = playerData.equippedSkills;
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
        
        knownSkills = playerData.knownSkills;
        equippedSkills = playerData.equippedSkills;
    }
}
