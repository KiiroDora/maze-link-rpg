using UnityEngine;

[CreateAssetMenu(menuName = "Skills/Enemy Skill Data")]
public class EnemySkillData : ScriptableObject
{
    public string skillName;

    public bool isMagic = false;

    public bool requiresPrompt = true;

    public bool waitTillComplete = false;

    public float enemySkillBasePower;  // for enemy attacks that trigger once the pattern ends

    public GuardPromptData pattern;

    public SkillType skillType;

    public SkillTargetType targetType;
}