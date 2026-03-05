using UnityEngine;

[CreateAssetMenu(menuName = "Skills/Skill Data")]
public class SkillData : ScriptableObject
{
    public string skillName;

    public int spCost;

    public float basePower = 1f;  // base damage multiplier for the skill

    public bool requiresPrompt = true;

    public ActionPromptData promptPattern;

    public SkillType skillType;

    public SkillTargetType targetType;
}

public enum SkillTargetType
{
    SINGLE_ENEMY,
    ALL_ENEMIES,
    SELF
}

public enum SkillType
{
    DAMAGE,  // deals damage
    HEAL,  // heals damage
    SUPPORT,  // buffs, debuffs, status effects(?)
    OTHER  // anything else
}