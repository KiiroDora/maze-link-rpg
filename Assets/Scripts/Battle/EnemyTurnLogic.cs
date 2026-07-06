using System.Collections.Generic;

public class EnemyTurnLogic
{
    public EnemySkillData skillData;  // the action enemy takes

    public BaseBattleUnit attacker;
    public List<BaseBattleUnit> targets;

    public GuardPromptData guardPattern;  // the pattern chosen for the action

    public EnemyTurnLogic(EnemySkillData skillData, BaseBattleUnit attacker, List<BaseBattleUnit> targets, GuardPromptData guardPattern)
    {
        this.skillData = skillData;
        this.attacker = attacker;
        this.targets = targets;
        this.guardPattern = guardPattern;
    }
}