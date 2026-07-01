using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager instance;
    public Action OnSceneLoaded;
    public static string sceneNameToLoad;  // TODO: make this an array when multiple save slots become a thing


    void Awake()
    {
        if (instance != null && instance != this)  // singleton
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public void LoadScene(string sceneName)  
    {
        SceneManager.LoadScene(sceneName);
        OnSceneLoaded?.Invoke();
    }

    // TODO: add animations, transitions etc.
    public void LoadSceneWithCallback(string sceneName, Action callback)
    {
        StartCoroutine(LoadSceneAsyncCoroutine(sceneName, callback));
    }

    public IEnumerator LoadSceneAsyncCoroutine(string sceneName, Action callback)
    {
        var loading = SceneManager.LoadSceneAsync(sceneName);
        yield return loading;

        callback?.Invoke();
        OnSceneLoaded?.Invoke();
    }

    public void EnterBattle(EncounterData encounterData, string enemyObjectID, Vector3 playerPosition)
    {
        // create the encounter
        Encounter encounter = new(encounterData)
        {
            enemyID = enemyObjectID
        };

        GameManager.instance.returnSceneName = SceneManager.GetActiveScene().name;
        GameManager.instance.pendingEncounter = encounter;

        GameManager.instance.returnPosition = playerPosition;
        GameManager.instance.hasReturnPosition = true;

        LoadSceneWithCallback("BattleScene", null);
    }

    public void ExitBattle()
    {
        Encounter encounter = GameManager.instance.pendingEncounter;
        GameManager.instance.pendingEncounter = null;

        switch (encounter.encounterResult)
        {
            case Encounter.EncounterResult.WIN:
                GameManager.instance.defeatedSpawners.Add(encounter.enemyID);
                // TODO: set respawn points etc. (not here on a different gameobject)
            break;

            case Encounter.EncounterResult.LOSE:
                // placeholder
                /* TODO: intended function ->
                    - If Continue from last save is selected on the lose menu, tp to last save/checkpoint
                    - If Restart battle is selected, redo battle 
                    - If Quit to main menu is selected quit to main menu 
                */
                // TODO: Remove if unnecessary
            break;

            case Encounter.EncounterResult.RUN:
                // placeholder
                // TODO: Remove if unnecessary
            break;

            default:
            break;                                    
        }

        LoadSceneWithCallback(GameManager.instance.returnSceneName, null);

        GameManager.instance.encounterInvincibilityTime = 2f;
        GameManager.instance.StartInvincibility();
    }
}
