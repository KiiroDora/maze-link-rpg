using UnityEngine;

[CreateAssetMenu(menuName = "Skills/Enemy Skill Data")]
public class EnemySkillData : ScriptableObject
{
    public string skillName;

    public bool requiresPrompt = true;

    public GuardPromptData pattern;

    public SkillType skillType;

    public SkillTargetType targetType;
}