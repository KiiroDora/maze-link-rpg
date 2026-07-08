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
        // TODO: remove this and the resume time parts and simply make the battle manager cease to function once battle ends
        Time.timeScale = 0;  // pause time

        Encounter encounter = GameManager.instance.pendingEncounter;  // get encounter object

        switch (encounter.encounterResult)
        {
            case Encounter.EncounterResult.WIN:
                GameManager.instance.pendingEncounter = null;  // clear pending encounter

                GameManager.instance.defeatedSpawners.Add(encounter.enemyID);  // mark overworld enemy as defeated

                LoadSceneWithCallback(GameManager.instance.returnSceneName, null);  // load the overworld scene back

                GameManager.instance.encounterInvincibilityTime = 2f;  // start invincibility frames
                GameManager.instance.StartInvincibility();

                Time.timeScale = 1;  // resume time
            break;

            case Encounter.EncounterResult.LOSE:
                // TODO: close all other menus and make game over animation/visual
                GameOverUI.gameOverPanelInstance.SetActive(true);  // trigger game over menu
            break;

            case Encounter.EncounterResult.RUN:  // same as win but with no defeat
                GameManager.instance.pendingEncounter = null;  // clear pending encounter
                
                LoadSceneWithCallback(GameManager.instance.returnSceneName, null);

                GameManager.instance.encounterInvincibilityTime = 2f;
                GameManager.instance.StartInvincibility();
                
                Time.timeScale = 1;
            break;

            default:
            break;                                    
        }
    }
}
