public enum EnemyActionType  // enum for the action enemy takes
{
    BASIC_ATTACK,
    SKILL
}

public class EnemyTurnLogic  // contains information about the enemy turn execution, to be used by BattleManager
{
    public EnemyActionType actionType;
    public BaseBattleUnit target;

    public EnemyTurnLogic(EnemyActionType actionType, BaseBattleUnit target)
    {
        this.actionType = actionType;
        this.target = target;
    }
}


