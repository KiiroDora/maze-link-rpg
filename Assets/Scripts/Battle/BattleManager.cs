using System.Collections;
using System.Collections.Generic;
using Mono.Cecil;
using UnityEngine;

public enum BattleState {START, PLAYER, ENEMY, WIN, LOSE};
public enum PlayerActionType {ATTACK, SKILL, ITEM, RUN};
public enum PlayerPhaseState {COMMAND, TARGET, WAITING};

public class BattleManager : MonoBehaviour
{
    // Data received from the ScriptableObjects
    public PlayerUnit playerData;
    public EncounterData encounterData;

    // The classes used for battle
    public BaseBattleUnit playerUnit;
    public List<BaseBattleUnit> enemyUnits = new();  // list of enemies in the battle 

    // enum states
    public BattleState battleState;
    public PlayerActionType playerActionType;
    public PlayerPhaseState playerPhaseState;

    // MISC
    public Transform enemyInstantiateParent;  // parent object for all instantiated enemies, just for organization purposes
    SkillData selectedSkill;  // current selected skill when on the skill menu

    // singleton instance
    public static BattleManager instance;


    void Awake()
    {
        if (instance != null && instance != this)  // singleton
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }

        enemyInstantiateParent = GameObject.Find("Enemies").transform;
    }
    
    void Start()
    {
        ChangeState(BattleState.START);  // reset the battle state at the beginning
    }

    #region TURNS AND STATES
    public void ChangeState(BattleState newState)
    {
        battleState = newState;
        switch(battleState)
        {
            case BattleState.START:
                Debug.Log("START");
                StartCoroutine(InitializeBattle());
                break;
            case BattleState.PLAYER:
                BattleMessage.instance.Show("Player Turn");
                StartCoroutine(StartPlayerTurn());
                break;
            case BattleState.ENEMY:
                BattleMessage.instance.Show("Enemy Turn");
                StartCoroutine(StartEnemyTurn());
                break;
            case BattleState.WIN:
                StartCoroutine(WinBattle());
                break;
            case BattleState.LOSE:
                StartCoroutine(LoseBattle());
                break;
        }
    }

    // TODO: waitforseconds on all IEnumerators
    public IEnumerator InitializeBattle()
    {
        playerUnit = new BaseBattleUnit(playerData);  // set player unit 
        HUD_Manager.instance.InitializePlayer(playerUnit);  // set player HUD 

        foreach (EncounterSlot slot in encounterData.enemies)
        {
            // Create a new BattleUnit instance from the enemy data and add it to the enemy roster
            BaseBattleUnit enemyBattleUnit = new BaseBattleUnit(slot.enemyData);
            enemyUnits.Add(enemyBattleUnit);

            // Instantiate the enemy as a GameObject
            GameObject enemyGameObject = Instantiate(
                slot.enemyPrefab,
                slot.enemyPosition,
                Quaternion.identity,
                enemyInstantiateParent
            );

            enemyGameObject.GetComponent<EnemyView>().Initialize(enemyBattleUnit);  // linking the EnemyView with the BattleUnit
            enemyBattleUnit.SetGameObject(enemyGameObject);  // connect enemy battleunit with its gameObject
            HUD_Manager.instance.AddEnemy(enemyBattleUnit);  // set up enemy HUD

            enemyGameObject.name = enemyBattleUnit.unitName;  // TODO: Differentiating enemies with same name by adding A B C etc.
        }

        // TODO: HUD_Manager display battle entrance text
        
        ChangeState(BattleState.PLAYER);
        yield return null;
    }

    public IEnumerator StartPlayerTurn()
    {
        playerPhaseState = PlayerPhaseState.COMMAND;
        HUD_Manager.instance.playerHUD.actionButtons.SetActive(true);
        yield return null;
    }

    public IEnumerator StartEnemyTurn()
    {
        HUD_Manager.instance.playerHUD.actionButtons.SetActive(false);

        // create a list of enemy actions
        List<EnemyTurnLogic> queuedActions = new List<EnemyTurnLogic>();

        // create a copy of the list to prevent collection issues as enemies are removed off the list while iterating in the for loop
        List<BaseBattleUnit> enemyUnitsSnapshot = new List<BaseBattleUnit>(enemyUnits);  

        for (int i = 0; i < enemyUnitsSnapshot.Count; i++)  // avoiding foreach here to prevent collection modification
        {
            BaseBattleUnit enemy = enemyUnitsSnapshot[i];

            if (battleState != BattleState.ENEMY)  // failsafe to prevent enemy turns activating out of turn 
            {
                yield break;
            }

            if (enemy == null || !enemyUnits.Contains(enemy))  // skip if enemy is null or list is empty
            {
                continue;
            }

            EnemyTurnLogic turnLogic = enemy.DecideEnemyAction(playerUnit);  // get turn logic from enemy battleunit
            
            queuedActions.Add(turnLogic);  // add logic to queue list
        }

        for (int i = 0; i < queuedActions.Count; i++)  // go through all queued actions
        {
            EnemyTurnLogic action = queuedActions[i];

            bool guardFinished = false;  // failsafe bool

            if (action.guardPattern == null)  // failsafe for empty guard pattern
            {
                guardFinished = true;
            }
            else
            {
                yield return StartCoroutine( 
                    GuardPromptManager.instance.PlayPattern(  // play pattern, calculate and deal damage/heal for each node
                        action.guardPattern,
                        (hit) =>
                        {
                            if (hit == SkillPrompt.PromptHitType.PERFECT)  // if node is a perfect, skip the rest
                            {
                                Debug.Log("PERFECT");
                                return; 
                            }

                            float performanceMultiplier = GetHitMultiplier(hit, isEnemy: true);

                            switch (action.skillData.skillType)
                            {
                                case SkillType.DAMAGE:
                                    int baseDamageMultiplier = action.attacker.CalculateDamageMultiplier(action.target);
                                    int finalDamage = Mathf.RoundToInt(baseDamageMultiplier * performanceMultiplier * action.skillData.pattern.currentNode.basePower);
                                    action.target.TakeDamage(finalDamage);
                                    break;

                                case SkillType.HEAL:  // TODO: edit to calculate the base multiplier properly via intel
                                    int healAmount = Mathf.RoundToInt(action.attacker.intel * performanceMultiplier * action.skillData.pattern.currentNode.basePower);
                                    action.target.hp = Mathf.Min(action.target.hp + healAmount, action.target.maxhp);
                                    action.target.OnHPChanged?.Invoke();
                                    break;
                            }
                        },
                        () =>
                        {
                            guardFinished = true;  // mark pattern as finished
                        }
                    )
                );
            }

            while (!guardFinished)  // block coroutine until guard pattern finishes
            {
                yield return null;
            }
        }

        if (battleState == BattleState.ENEMY) 
        {
            ChangeState(BattleState.PLAYER);  // change to player turn if on enemy turn
        }
    }

    public IEnumerator WinBattle()
    {
        BattleMessage.instance.Show("Victory!");
        yield return null;
    }

    public IEnumerator LoseBattle()
    {
        Debug.Log("GAMEOVER");  // placeholder
        yield return null;
    }
    #endregion


    #region PLAYER ACTIONS
    public void OnPlayerAttack()
    {
        // ensurance that player can't act on enemy turn or when selecting a target
        if (battleState != BattleState.PLAYER || playerPhaseState != PlayerPhaseState.COMMAND)  
        return;
        StartCoroutine(PlayerAttack());
    }

    public void OnPlayerSkill()
    {
        if (battleState != BattleState.PLAYER || playerPhaseState != PlayerPhaseState.COMMAND) 
        return;
        StartCoroutine(PlayerSkill());
    }

    public void OnPlayerItem()
    {
        if (battleState != BattleState.PLAYER || playerPhaseState != PlayerPhaseState.COMMAND) 
        return;
        StartCoroutine(PlayerItem());
    }

    public void OnPlayerRun()
    {
        if (battleState != BattleState.PLAYER || playerPhaseState != PlayerPhaseState.COMMAND) 
        return;
        StartCoroutine(PlayerRun());
    }

    public void OnTargetSelected(BaseBattleUnit target)
    {
        Debug.Log("Selected " + target);
        playerPhaseState = PlayerPhaseState.WAITING;
        StartCoroutine(ExecuteSkill(target, selectedSkill));
    }

    float GetHitMultiplier(SkillPrompt.PromptHitType hit, bool isEnemy)  // returns attack or guard multiplier depending on performance
    {
        switch (hit)
        {
            case SkillPrompt.PromptHitType.PERFECT:
                if (!isEnemy)
                {
                    return 1.5f;
                } 
                else
                {
                    return 0;
                }
            case SkillPrompt.PromptHitType.GOOD:
                if (!isEnemy)
                {
                    return 1f;
                } 
                else
                {
                    return 0.5f;
                }
            default:
                if (!isEnemy)
                {
                    return 0f;
                } 
                else
                {
                    return 1f;
                }
        }
    }

    public IEnumerator ExecuteSkill(BaseBattleUnit target, SkillData skill)
    {
        yield return new WaitForSeconds(0.5f);

        if (battleState != BattleState.PLAYER)  // failsafe to prevent state confusion
        {
            yield break; 
        }

        List<BaseBattleUnit> targets = new List<BaseBattleUnit>();  // set targets
        switch (skill.targetType)
        {
            case SkillTargetType.SINGLE_TARGET:
                targets.Add(target);
                break;

            case SkillTargetType.ALL_TARGETS:
                targets.AddRange(enemyUnits);
                break;

            case SkillTargetType.SELF:
                targets.Add(playerUnit);
                break;
        }

        BattleMessage.instance.Show(playerUnit.unitName + " used " + skill.skillName + "!");  // attack message

        bool patternFinished = false;

        yield return StartCoroutine(
            PromptManager.instance.PlayPattern(  // play pattern, calculate and deal damage/heal for each node
                skill.promptPattern,
                (hit) =>
                {
                    if (hit == SkillPrompt.PromptHitType.MISS)  // if node is a miss, skip the rest
                    {
                        Debug.Log("MISS!");
                        return; 
                    }

                    float performanceMultiplier = GetHitMultiplier(hit, isEnemy: false);

                    foreach (var t in targets)  // execute effects on each target
                    {
                        if (t == null) 
                        {
                            continue;
                        }
                        switch (skill.skillType)
                        {
                            case SkillType.DAMAGE:
                                int baseDamageMultiplier = playerUnit.CalculateDamageMultiplier(t);
                                int finalDamage = Mathf.RoundToInt(baseDamageMultiplier * performanceMultiplier * skill.promptPattern.currentNode.basePower);
                                t.TakeDamage(finalDamage);
                                break;

                            case SkillType.HEAL:  // TODO: edit to calculate the base multiplier properly via intel
                                int healAmount = Mathf.RoundToInt(playerUnit.intel * performanceMultiplier * skill.promptPattern.currentNode.basePower);
                                t.HealDamage(healAmount);
                                break;
                        }
                    }
                },
                () =>
                {
                    patternFinished = true;  // mark pattern as finished
                }
            )
        );

        while (!patternFinished)  // wait for pattern to finish
        {
            yield return null;
        }

        yield return new WaitForSeconds(0.5f); // animations and shit go here

        foreach (var t in targets) // enemies die after pattern executes instead of the instance of damage being dealt
        {
            if (t.hp <= 0 && !t.isPlayer)
            {
                t.Die();
            }
        }

        if (battleState != BattleState.PLAYER)  // stop coroutine if player turn is over by this point (ex. via gameover or win)
        {
            yield break;
        }

        ChangeState(BattleState.ENEMY);  // otherwise change to enemy turn
    }

    public void OnSkillSelected(SkillData skill)
    {
        if (battleState != BattleState.PLAYER)  // failsafe
        {
            return; 
        }

        if (playerUnit.sp < skill.spCost)
        {
            Debug.Log("Not enough sp!");
            return;
        }

        selectedSkill = skill;
        playerUnit.ConsumeSP(skill.spCost);

        playerPhaseState = PlayerPhaseState.WAITING;
        SkillUIManager.instance.Hide();

        switch (skill.targetType)
        {
            case SkillTargetType.SINGLE_TARGET:
                playerPhaseState = PlayerPhaseState.TARGET;
                break;

            case SkillTargetType.ALL_TARGETS:
                StartCoroutine(ExecuteSkill(null, skill));
                break;

            case SkillTargetType.SELF:
                StartCoroutine(ExecuteSkill(playerUnit, skill));
                break;
        }
    }

    public IEnumerator PlayerAttack()  // TODO: remove this and attack command in general
    {
        Debug.Log("ATTACK");
        playerActionType = PlayerActionType.ATTACK;
        playerPhaseState = PlayerPhaseState.TARGET;

        yield return null;
        // TODO: Camera zoom out and show enemies
    }

    public IEnumerator PlayerSkill()
    {
        playerActionType = PlayerActionType.SKILL;

        SkillUIManager.instance.ShowSkills(playerUnit.equippedSkills);

        yield return null;
    }

    public IEnumerator PlayerItem()
    {
        Debug.Log("ITEM");
        playerActionType = PlayerActionType.ITEM;
        yield return null;
    }

    public IEnumerator PlayerRun()
    {
        Debug.Log("RUN");
        playerActionType = PlayerActionType.RUN;
        yield return null;
    }
    #endregion


    #region ENEMY ACTIONS
    public void NotifyEnemyDefeated(BaseBattleUnit enemy)
    {
        enemyUnits.Remove(enemy);  // remove enemy from list
        HUD_Manager.instance.RemoveEnemy(enemy);  // remove enemy HUD

        if (enemyUnits.Count == 0 && battleState != BattleState.LOSE)
        {
            ChangeState(BattleState.WIN);  // if roster is empty trigger WinBattle via ChangeState
        }
    }
    #endregion
}
