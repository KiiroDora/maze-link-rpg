public class EnemyTurnLogic
{
    public EnemySkillData skillData;  // the action enemy takes

    public BaseBattleUnit attacker;
    public BaseBattleUnit target;

    public GuardPromptData guardPattern;  // the pattern chosen for the action

    public EnemyTurnLogic(EnemySkillData skillData, BaseBattleUnit attacker, BaseBattleUnit target, GuardPromptData guardPattern)
    {
        this.skillData = skillData;
        this.attacker = attacker;
        this.target = target;
        this.guardPattern = guardPattern;
    }
}