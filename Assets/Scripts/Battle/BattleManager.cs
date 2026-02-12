using System.Collections;
using UnityEngine;

public enum BattleState {START, PLAYER, ENEMY, WIN, LOSE};

public class BattleManager : MonoBehaviour
{
    public BattleState battleState;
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
    }
    
    void Start()
    {
        ChangeState(BattleState.START);  // reset the battle state at the beginning
    }

    public void ChangeState(BattleState newState)
    {
        battleState = newState;
        switch(battleState)
        {
            case BattleState.START:
                StartCoroutine(InitializeBattle());
                break;
            case BattleState.PLAYER:
                StartCoroutine(StartPlayerTurn());
                break;
            case BattleState.ENEMY:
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

    public IEnumerator InitializeBattle()
    {
        yield return null;
        // set up enemy list, instantiate game objects
        // HUD_Manager: display battle entrance text
        // ChangeState to player turn
    }

    public IEnumerator StartPlayerTurn()
    {
        yield return null;
    }

    public IEnumerator StartEnemyTurn() 
    {
        yield return null;
    }

    public IEnumerator WinBattle()
    {
        yield return null;
    }

    public IEnumerator LoseBattle()
    {
        yield return null;
    }
    
}
