using System.Collections;
using System.Collections.Generic;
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

    // singleton instance
    public static BattleManager instance;

    // TODO: #1 -> Enemy turn, HUD text updates, HUD HP/SP displays for player and HP display for enemy, Game Over and Win Battle
    // TODO: #2 -> Action Commands
    // TODO: #3 -> Skills menu and implementation
    // TODO: #4 -> Items menu and implementation + Inventory (must be functional BOTH for overworld and battle)
    // TODO: #5 -> Run and battle/overworld transition
    // TODO: #6 -> Set Overworld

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
                Debug.Log("PLAYER");
                StartCoroutine(StartPlayerTurn());
                break;
            case BattleState.ENEMY:
                Debug.Log("ENEMY");
                StartCoroutine(StartEnemyTurn());
                break;
            case BattleState.WIN:
                Debug.Log("WIN");
                StartCoroutine(WinBattle());
                break;
            case BattleState.LOSE:
                Debug.Log("LOSE");
                StartCoroutine(LoseBattle());
                break;
        }
    }

    // TODO: waitforseconds on all IEnumerators
    public IEnumerator InitializeBattle()
    {
        playerUnit = new BaseBattleUnit(playerData);  // set player unit (will probably need updating)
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

            enemyGameObject.name = enemyBattleUnit.unitName;  // TODO: Differentiating enemies with same name by adding A B C etc.
        }

        // TODO: HUD_Manager display battle entrance text
        
        ChangeState(BattleState.PLAYER);
        yield return null;
    }

    public IEnumerator StartPlayerTurn()
    {
        playerPhaseState = PlayerPhaseState.COMMAND;
        //TODO: HUD_Manager -> Show player command menu
        yield return null;
    }

    public IEnumerator StartEnemyTurn() 
    {
        yield return null;
    }

    public IEnumerator WinBattle()
    {
        Debug.Log("YOU WIN");
        yield return null;
    }

    public IEnumerator LoseBattle()
    {
        Debug.Log("YOU LOSE");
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
        StartCoroutine(ExecutePlayerAction(target));
    }


    public IEnumerator ExecutePlayerAction(BaseBattleUnit target)
    {
        // TODO: make this modular for Skill and Item usage

        int damage = playerUnit.CalculateDamage(target);
        Debug.Log(playerUnit.baseData.unitName + " dealt " + damage + " damage to " + target.baseData.unitName + "!");
        target.TakeDamage(damage);

        // TODO: HUD_Manager -> enemy hp update
        // animations and shit
        yield return null;

        ChangeState(BattleState.ENEMY);
    }

    public IEnumerator PlayerAttack()
    {
        Debug.Log("ATTACK");
        playerActionType = PlayerActionType.ATTACK;
        playerPhaseState = PlayerPhaseState.TARGET;

        yield return null;
        // TODO: Camera zoom out and show enemies
    }

    public IEnumerator PlayerSkill()
    {
        Debug.Log("SKILL");
        playerActionType = PlayerActionType.SKILL;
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
}
