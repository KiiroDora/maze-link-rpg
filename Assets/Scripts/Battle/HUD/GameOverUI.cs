using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    public static GameObject gameOverPanelInstance;
    public GameObject gameOverPanel;

    void Start()
    {
        // pass the reference to the static gameobject
        gameOverPanelInstance = gameOverPanel;
    }

    public void OnRetryBattle()
    {
        SaveManager.instance.LoadBattle();

        Encounter encounter = GameManager.instance.pendingEncounter;
        GameManager.instance.pendingEncounter = null;  // clear pending encounter

        SceneTransitionManager.instance.EnterBattle(encounter.encounterData, encounter.enemyID, GameManager.instance.returnPosition);
    }

    public void OnReturnToLastSave()
    {
        GameManager.instance.pendingEncounter = null;  // clear pending encounter

        // TODO: this is kinda hacky and might start problems later on
        // we load the game twice, once to get the sceneNameToLoad
        // then once more after the scene loads to load the scene related data like player position
        // ideally we should make a special method in save system that only saves/loads the sceneNameToLoad 
        // (playerprefs is too hacky esp. for multiple save slots)
        SaveManager.instance.Load();  
        GameManager.instance.hasReturnPosition = false;

        SceneTransitionManager.instance.LoadSceneWithCallback(SceneTransitionManager.sceneNameToLoad, () => 
            {
                SaveManager.instance.Load();
                GameManager.instance.ExitMenuMode();
            }
        );
    }

    public void OnReturnToMainMenu()
    {
        GameManager.instance.pendingEncounter = null;  // clear pending encounter

        GameManager.instance.hasReturnPosition = false;

        // TODO: modularize the main menu name, this is too unreliable
        SceneTransitionManager.instance.LoadSceneWithCallback("MainMenu", () =>
            {
                GameManager.instance.EnterMenuMode();
            }
        );
    }
}
