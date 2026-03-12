public enum EnemyActionType  // enum for the action enemy takes
{
    BASIC_ATTACK,
    SKILL
}

public class EnemyTurnLogic
{
    public EnemyActionType actionType;  // the action enemy takes

    public BaseBattleUnit attacker;
    public BaseBattleUnit target;

    public GuardPromptData guardPattern;  // the pattern chosen for the action

    public EnemyTurnLogic(EnemyActionType actionType, BaseBattleUnit attacker, BaseBattleUnit target, GuardPromptData guardPattern)
    {
        this.actionType = actionType;
        this.attacker = attacker;
        this.target = target;
        this.guardPattern = guardPattern;
    }
}