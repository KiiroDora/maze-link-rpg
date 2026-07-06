using UnityEngine;

[CreateAssetMenu(menuName = "Skills/Skill Data")]
public class SkillData : ScriptableObject
{
    public string skillName;

    public int spCost;

    public float skillBasePower;  // for skills that deal damage once after pattern ends only

    public string description;

    public bool isMagic = false;

    public bool requiresPrompt = true;

    public bool waitTillComplete = false;

    public ActionPromptData promptPattern;

    public SkillType skillType;

    public SkillTargetType targetType;
}

public enum SkillTargetType
{
    SINGLE_TARGET,
    ALL_TARGETS,
    SELF
}

public enum SkillType
{
    DAMAGE,  // deals damage
    HEAL,  // heals damage
    SUPPORT,  // buffs, debuffs, status effects(?)
    OTHER  // anything else
}