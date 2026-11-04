using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum BattleState {START, PLAYER, ENEMY, WIN, LOSE, END};
public enum PlayerActionType {NONE, SKILL, ITEM, RUN};
public enum PlayerPhaseState {COMMAND, TARGET, WAITING};

public class BattleManager : MonoBehaviour, ISaveable
{
    // Data received from the ScriptableObjects
    public PlayerUnitData playerData;
    public Encounter encounter;

    // The classes used for battle
    public BasePlayerBattleUnit playerUnit;
    public List<BaseEnemyBattleUnit> enemyUnits = new();  // list of enemies in the battle 

    // enum states
    public BattleState battleState;
    public PlayerActionType playerActionType;
    public PlayerPhaseState playerPhaseState;

    // Skill related
    public List<QueuedSkill> linkedSkills = new List<QueuedSkill>();  // list of skills chosen for execution and their targets
    QueuedSkill currentQueuedSkill;  // current queued skill when executing skills
    public static int maxLinkedSkills = 3;
    public static int spAtSkillSelect = 0;

    // MISC
    public Transform enemyInstantiateParent;  // parent object for all instantiated enemies, just for organization purposes
    public bool isSelectingTarget;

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

        GameManager.instance.UnlockCursor();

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
            default:
                break;
        }
    }

    // TODO: waitforseconds on all IEnumerators
    public IEnumerator InitializeBattle()
    {
        // get current player and encounter data
        playerData = GameManager.instance.playerData;
        encounter = GameManager.instance.pendingEncounter;

        playerUnit = new BasePlayerBattleUnit(playerData);  // set player unit 
        HUD_Manager.instance.InitializePlayer(playerUnit);  // set player HUD 
        spAtSkillSelect = playerUnit.sp;

        foreach (EncounterSlot slot in encounter.encounterData.enemies)
        {
            // Create a new BattleUnit instance from the enemy data and add it to the enemy roster
            BaseEnemyBattleUnit enemyBattleUnit = new BaseEnemyBattleUnit(slot.enemyData);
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
            HUD_Manager.instance.AddTargetUI(enemyBattleUnit);  // set up target UI for enemy HUD

            enemyGameObject.name = enemyBattleUnit.unitName;  // TODO: Differentiating enemies with same name by adding A B C etc.
        }

        // TODO: HUD_Manager display battle entrance text

        SaveManager.instance.SaveBattle();  // save battle data
        
        ChangeState(BattleState.PLAYER);
        yield return null;
    }

    public IEnumerator StartPlayerTurn()
    {
        yield return new WaitForSeconds(0.5f);
        playerPhaseState = PlayerPhaseState.COMMAND;
        HUD_Manager.instance.playerHUD.actionButtons.SetActive(true);
        yield return null;
    }

    public IEnumerator StartEnemyTurn()
    {
        yield return new WaitForSeconds(0.5f);
        playerActionType = PlayerActionType.NONE;

        HUD_Manager.instance.playerHUD.actionButtons.SetActive(false);

        // create a list of enemy actions
        List<EnemyTurnLogic> queuedActions = new List<EnemyTurnLogic>();

        // create a copy of the list to prevent collection issues as enemies are removed off the list while iterating in the for loop
        List<BaseEnemyBattleUnit> enemyUnitsSnapshot = new List<BaseEnemyBattleUnit>(enemyUnits);  

        for (int i = 0; i < enemyUnitsSnapshot.Count; i++)  // avoiding foreach here to prevent collection modification
        {
            BaseEnemyBattleUnit enemy = enemyUnitsSnapshot[i];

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
                if (!action.skillData.waitTillComplete)
                {
                    yield return StartCoroutine( 
                        GuardPromptManager.instance.PlayPattern(  // play pattern, calculate and deal damage/heal for each node
                            action.guardPattern,
                            (hit) =>
                            {
                                if (hit == SkillPrompt.PromptHitType.PERFECT)  // if node is a perfect, skip the rest
                                {
                                    foreach (var t in action.targets)  
                                    {
                                        HUD_Manager.instance.SpawnDamageText(t, 0, isMiss:true);
                                    }

                                    return; 
                                }

                                float performanceMultiplier = GetHitMultiplier(hit, isEnemy: true);
                                
                                foreach (var t in action.targets)  // execute effects on each target
                                { 
                                    switch (action.skillData.skillType)
                                    {
                                        case SkillType.DAMAGE:
                                            int baseDamageMultiplier = action.attacker.CalculateDamageMultiplier(t, action.skillData.isMagic);
                                            int finalDamage = Mathf.RoundToInt(baseDamageMultiplier * performanceMultiplier * action.skillData.pattern.currentNode.basePower);
                                            t.TakeDamage(finalDamage);
                                            HUD_Manager.instance.SpawnDamageText(t, finalDamage);  // TODO: modify to fit position
                                            break;

                                        case SkillType.HEAL:  
                                            int healAmount = Mathf.RoundToInt(action.attacker.intel / 2f * performanceMultiplier * action.skillData.pattern.currentNode.basePower);
                                            t.hp = Mathf.Min(t.hp + healAmount, t.maxhp);
                                            t.OnHPChanged?.Invoke();
                                            HUD_Manager.instance.SpawnDamageText(t, healAmount, isHeal:true);  // TODO: modify to fit position
                                            break;
                                    }
                                }
                            },
                            () =>
                            {
                                guardFinished = true;  // mark pattern as finished
                            }
                        )
                    );
                }
                
                else
                {
                    float totalMultiplier = 0f;

                    yield return StartCoroutine( 
                        GuardPromptManager.instance.PlayPattern(  // play pattern, calculate and deal damage/heal once pattern ends
                            action.guardPattern,
                            (hit) =>
                            {
                                totalMultiplier += GetHitMultiplier(hit, isEnemy: true);
                            },
                            () =>
                            {
                                float finalMultiplier = totalMultiplier / action.skillData.pattern.nodes.Count;

                                if (finalMultiplier <= 0f)  // if pattern is perfected, skip the rest
                                {
                                    foreach (var t in action.targets) 
                                    {
                                        HUD_Manager.instance.SpawnDamageText(t, 0, isMiss:true); 
                                    }
                                }

                                else {
                                    foreach (var t in action.targets) 
                                    {
                                        switch (action.skillData.skillType)
                                        {
                                            case SkillType.DAMAGE:
                                                int baseDamageMultiplier = action.attacker.CalculateDamageMultiplier(t, action.skillData.isMagic);
                                                int finalDamage = Mathf.RoundToInt(baseDamageMultiplier * finalMultiplier * action.skillData.enemySkillBasePower);
                                                t.TakeDamage(finalDamage);
                                                HUD_Manager.instance.SpawnDamageText(t, finalDamage);  // TODO: modify to fit position
                                                break;

                                            case SkillType.HEAL:  
                                                int healAmount = Mathf.RoundToInt(action.attacker.intel / 2f * finalMultiplier * action.skillData.enemySkillBasePower);
                                                t.hp = Mathf.Min(t.hp + healAmount, t.maxhp);
                                                t.OnHPChanged?.Invoke();
                                                HUD_Manager.instance.SpawnDamageText(t, healAmount, isHeal:true);  // TODO: modify to fit position
                                                break;
                                        }
                                    }
                                }

                                guardFinished = true;  // mark pattern as finished
                            }
                        )
                    );
                }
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
        yield return new WaitForSeconds(1f);

        ExitBattle(Encounter.EncounterResult.WIN);
    }

    public IEnumerator EscapeBattle()
    {
        BattleMessage.instance.Show("Ran away...");
        yield return new WaitForSeconds(1f);
        
        ExitBattle(Encounter.EncounterResult.RUN);
    }

    public IEnumerator LoseBattle()
    {
        Debug.Log("GAMEOVER");  // placeholder
        yield return new WaitForSeconds(1f);
        
        // TODO: make gameover menu and returning to overworld becomes an option and not mandatory. find way to redo battles 
        ExitBattle(Encounter.EncounterResult.LOSE);
    }

    void ExitBattle(Encounter.EncounterResult result)
    {
        // reset sp and update player data
        GameManager.instance.playerData = playerUnit.GetUpdatedPlayerData();
        linkedSkills.Clear();
        playerPhaseState = PlayerPhaseState.COMMAND;

        ChangeState(BattleState.END);
        
        // set result
        encounter.encounterResult = result;

        // handle transition
        // TODO: later this will transition scenes
        SceneTransitionManager.instance.ExitBattle();
    }
    #endregion


    #region PLAYER ACTIONS

    public void OnPlayerSkill()
    {
        if (battleState != BattleState.PLAYER || playerPhaseState != PlayerPhaseState.COMMAND)
        {
            return;
        }

        spAtSkillSelect = playerUnit.sp;
        StartCoroutine(PlayerSkill());
    }

    public void OnPlayerItem()
    {
        if (battleState != BattleState.PLAYER || playerPhaseState != PlayerPhaseState.COMMAND) 
        {
            return;
        }

        StartCoroutine(PlayerItem());
    }

    public IEnumerator PlayerSkill()
    {
        playerActionType = PlayerActionType.SKILL;

        ItemUIManager.instance.OnCancelPressed();
        SkillUIManager.instance.ShowSkills(playerUnit.equippedSkills);

        yield return null;
    }

    public IEnumerator PlayerItem()
    {
        playerActionType = PlayerActionType.ITEM;

        SkillUIManager.instance.OnCancelPressed();
        ItemUIManager.instance.ShowItemsBattle();

        yield return null;
    }

    public IEnumerator PlayerRun()
    {
        Debug.Log("RUN");
        playerActionType = PlayerActionType.RUN;
        yield return EscapeBattle();
    }

    public void OnPlayerRun()
    {
        if (battleState != BattleState.PLAYER || playerPhaseState != PlayerPhaseState.COMMAND) 
        {
            return;
        }

        playerPhaseState = PlayerPhaseState.WAITING;
        HUD_Manager.instance.playerHUD.actionButtons.SetActive(false);

        StartCoroutine(PlayerRun());
    }

    public void OnTargetSelected(BaseBattleUnit target)
    {
        if (playerPhaseState != PlayerPhaseState.TARGET)  // only runs on target phase
        {
            return; 
        }

        if (!isSelectingTarget)  // prevent double clicking
        {
            return;
        }
        isSelectingTarget = false;

        if (currentQueuedSkill != null)
        {
            currentQueuedSkill.target = target;
        }

        SkillUIManager.instance.Show();

        foreach (var enemy in enemyUnits)
        {
            HUD_Manager.instance.GetTargetUI(enemy)?.SetActiveState(false);
        }

        playerPhaseState = PlayerPhaseState.COMMAND;  // return to skill selection
    }

    public void OnItemSelected(Item item)
    {
        if (battleState != BattleState.PLAYER || playerPhaseState != PlayerPhaseState.COMMAND)
        {
            return;
        }

        playerPhaseState = PlayerPhaseState.WAITING;
        HUD_Manager.instance.playerHUD.actionButtons.SetActive(false);

        ItemUIManager.instance.Hide();

        StartCoroutine(UseItem(item));
    }

    IEnumerator UseItem(Item item)
    {
        BattleMessage.instance.Show(playerUnit.unitName + " used " + item.itemName + "!");

        yield return new WaitForSeconds(0.5f);

        bool success = InventoryManager.instance.UseItem(item);

        if (!success)
        {
            Debug.Log("Failed item usage");
        }

        yield return new WaitForSeconds(0.5f);

        if (battleState == BattleState.PLAYER)
        {
            ChangeState(BattleState.ENEMY);
        }
    }

    #endregion

    #region SKILLS
    public class QueuedSkill  // class that holds a skill and its target
    {
        public SkillData skill;
        public BaseBattleUnit target;

        public QueuedSkill(SkillData skill)
        {
            this.skill = skill;
            target = null;
        }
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

    public void ExecuteLinkedSkills()
    {
        if (linkedSkills.Count == 0) 
        {
            SkillUIManager.instance.skillMenuButton.interactable = true;
            return; 
        }

        foreach (var queued in linkedSkills)  // check if all single target skills have targets
        {
            if (queued.skill.targetType == SkillTargetType.SINGLE_TARGET && queued.target == null)
            {
                Debug.Log(queued.skill.name + " is missing target");
                return;
            }
        }

        SkillUIManager.instance.Hide();

        StartCoroutine(ExecuteSkillSequence());  // the actual coroutine that manages the execution
    }

    IEnumerator ExecuteSkillSequence()
    {
        playerPhaseState = PlayerPhaseState.WAITING;
        HUD_Manager.instance.playerHUD.actionButtons.SetActive(false);

        foreach (var queued in linkedSkills)
        {
            SkillData skill = queued.skill;

            if (skill.targetType == SkillTargetType.SINGLE_TARGET)
            {
                yield return StartCoroutine(ExecuteSkill(queued.target, skill));
            }
            else if (skill.targetType == SkillTargetType.ALL_TARGETS)
            {
                yield return StartCoroutine(ExecuteSkill(null, skill));
            }
            else if (skill.targetType == SkillTargetType.SELF)
            {
                yield return StartCoroutine(ExecuteSkill(playerUnit, skill));
            }
        }

        linkedSkills.Clear();

        foreach (var t in enemyUnits.ToArray()) // enemies die after all pattern execute instead of the instance of damage being dealt
        {
            if (t.hp <= 0 && !t.IsPlayer)
            {
                t.Die();
            }
        }

        if (battleState == BattleState.PLAYER)  // when the list ends, skip to enemy turn
        {
            ChangeState(BattleState.ENEMY);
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

        if (skill.waitTillComplete)  // play pattern, calculate and deal damage/heal once after pattern ends
        {
            float totalMultiplier = 0f;

            yield return StartCoroutine(
                PromptManager.instance.PlayPatternWaitComplete(  // play pattern, calculate and deal damage/heal for each node
                    skill.promptPattern,
                    (hit) =>
                    {
                        totalMultiplier += GetHitMultiplier(hit, isEnemy: false);
                    },
                    () =>
                    {
                        float finalMultiplier = totalMultiplier / skill.promptPattern.nodes.Count;

                        if (finalMultiplier <= 0f) 
                        {
                            foreach (var t in targets)
                            {
                                if (t != null) 
                                {
                                    HUD_Manager.instance.SpawnDamageText(t, 0, isMiss:true);
                                }
                            }
                        }

                        else {
                            foreach (var t in targets)  // execute effects on each target
                            {
                                if (t == null) 
                                {
                                    continue;
                                }
                                switch (skill.skillType)
                                {
                                    case SkillType.DAMAGE:
                                        int baseDamageMultiplier = playerUnit.CalculateDamageMultiplier(t, skill.isMagic);
                                        int finalDamage = Mathf.RoundToInt(baseDamageMultiplier * finalMultiplier * skill.skillBasePower);
                                        t.TakeDamage(finalDamage);
                                        HUD_Manager.instance.SpawnDamageText(t, finalDamage);
                                        break;

                                    case SkillType.HEAL:  // TODO: edit to calculate the base multiplier properly via intel
                                        int healAmount = Mathf.RoundToInt(playerUnit.intel / 2f * finalMultiplier * skill.skillBasePower);
                                        t.HealDamage(healAmount);
                                        HUD_Manager.instance.SpawnDamageText(t, healAmount, isHeal:true);
                                        break;
                                }
                            }
                        }

                        patternFinished = true;  // mark pattern as finished
                    }
                )
            );
        }

        else 
        {
            yield return StartCoroutine(
                PromptManager.instance.PlayPattern(  // play pattern, calculate and deal damage/heal for each node
                    skill.promptPattern,
                    (hit) =>
                    {
                        if (hit == SkillPrompt.PromptHitType.MISS)  // if node is a miss, skip the rest
                        {
                            foreach (var t in targets)
                            {
                                if (t != null) 
                                {
                                    HUD_Manager.instance.SpawnDamageText(t, 0, isMiss:true);
                                }
                            }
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
                                    int baseDamageMultiplier = playerUnit.CalculateDamageMultiplier(t, skill.isMagic);
                                    int finalDamage = Mathf.RoundToInt(baseDamageMultiplier * performanceMultiplier * skill.promptPattern.currentNode.basePower);
                                    t.TakeDamage(finalDamage);
                                    HUD_Manager.instance.SpawnDamageText(t, finalDamage);
                                    break;

                                case SkillType.HEAL:  // TODO: edit to calculate the base multiplier properly via intel
                                    int healAmount = Mathf.RoundToInt(playerUnit.intel / 2f * performanceMultiplier * skill.promptPattern.currentNode.basePower);
                                    t.HealDamage(healAmount);
                                    HUD_Manager.instance.SpawnDamageText(t, healAmount, isHeal:true);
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
        }

        
        while (!patternFinished)  // wait for pattern to finish
        {
            yield return null;
        }

        yield return new WaitForSeconds(0.5f); // animations and shit go here

        if (battleState != BattleState.PLAYER)  // stop coroutine if player turn is over by this point (ex. via gameover or win)
        {
            yield break;
        }

        playerPhaseState = PlayerPhaseState.WAITING;  // otherwise return to waiting for next skill or turn end
    }

    public void OnSkillSelected(SkillData skill)
    {
        if (battleState != BattleState.PLAYER)  // failsafe
        {
            return; 
        }

        if (linkedSkills.Count >= maxLinkedSkills)
        {
            Debug.Log("Max linked skill limit reached");
            return;
        }

        if (playerUnit.sp < skill.spCost)
        {
            Debug.Log("Not enough SP!");
            return;
        }

        QueuedSkill queued = new QueuedSkill(skill);  // create new skill-target data
        linkedSkills.Add(queued);

        SkillUIManager.instance.OnSkillAdded(skill);

        if (skill.targetType == SkillTargetType.SINGLE_TARGET)  // target immediately for single targetting skills
        {
            currentQueuedSkill = queued;

            isSelectingTarget = true;
            playerPhaseState = PlayerPhaseState.TARGET;
            foreach (var enemy in enemyUnits)
            {
                HUD_Manager.instance.GetTargetUI(enemy)?.SetActiveState(true);
            }

            SkillUIManager.instance.Hide();
            BattleMessage.instance.Show("Select a target.");
        }
    }
    #endregion

    #region ENEMY ACTIONS
    public void NotifyEnemyDefeated(BaseEnemyBattleUnit enemy)
    {
        enemyUnits.Remove(enemy);  // remove enemy from list
        HUD_Manager.instance.RemoveEnemy(enemy);  // remove enemy HUD
        HUD_Manager.instance.RemoveTargetUI(enemy);  // remove target UI

        if (enemyUnits.Count == 0 && battleState != BattleState.LOSE)
        {
            ChangeState(BattleState.WIN);  // if roster is empty trigger WinBattle via ChangeState
        }
    }
    #endregion

    #region SAVE
    public struct PlayerBattleSaveData
    {
        public string name;
        public int level;
        public int maxhp, hp, maxsp, sp, str, con, intel, res;
        public List<SkillData> knownSkills;
        public List<SkillData> equippedSkills;
        public int maxEquippableSkills;

        // PlayerBattleSaveData only
        public List<InventorySlot> inventory;
    }

    string ISaveable.UID => "PlayerBattle";

    object ISaveable.CaptureState()
    {
        return new PlayerBattleSaveData
        {
            name = playerData.name,

            level = playerData.level,
            maxhp = playerData.maxhp,
            hp = playerData.hp,
            maxsp = playerData.maxsp,
            sp = playerData.sp,
            str = playerData.str,
            con = playerData.con,
            intel = playerData.intel,
            res = playerData.res,

            knownSkills = playerData.knownSkills,
            equippedSkills = playerData.equippedSkills,
            maxEquippableSkills = playerData.maxEquippableSkills,

            inventory = InventoryManager.instance.inventory,
        };
    }

    void ISaveable.LoadState(string state)
    {
        PlayerBattleSaveData save = JsonUtility.FromJson<PlayerBattleSaveData>(state);

        if (playerData == null)  // create new data from save if null
        {
            playerData = new PlayerUnitData(save);
        }
        else 
        {
            playerData.name = save.name;

            playerData.level = save.level;
            playerData.maxhp = save.maxhp;
            playerData.hp = save.hp;
            playerData.maxsp = save.maxsp;
            playerData.sp = save.sp;
            playerData.str = save.str;
            playerData.con = save.con;
            playerData.intel = save.intel;
            playerData.res = save.res;
            
            playerData.knownSkills = save.knownSkills;
            playerData.equippedSkills = save.equippedSkills;
            playerData.maxEquippableSkills = save.maxEquippableSkills;

            InventoryManager.instance.inventory.Clear();
            InventoryManager.instance.inventory = save.inventory;
        }
    }
    #endregion
}
