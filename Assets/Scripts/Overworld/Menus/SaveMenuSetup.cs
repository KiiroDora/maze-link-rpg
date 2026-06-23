using UnityEngine;
using UnityEngine.UI;

public class SaveMenuSetup : MonoBehaviour
{
    public Button saveButton;
    public Button loadButton;
    public Button restButton;
    public Button closeButton;


    void Start()
    {
        saveButton.onClick.AddListener(() => {
            SaveManager.instance.Save();
            GameManager.instance.ExitMenuMode();
        });

        loadButton.onClick.AddListener(() => {
            // TODO: this is kinda hacky and might start problems later on
            // we load the game twice, once to get the sceneNameToLoad
            // then once more after the scene loads to load the scene related data like player position
            // ideally we should make a special method in save system that only saves/loads the sceneNameToLoad 
            // (playerprefs is too hacky esp. for multiple save slots)
            SaveManager.instance.Load();  
            SceneTransitionManager.instance.LoadSceneWithCallback(SceneTransitionManager.sceneNameToLoad, () => 
                {
                    SaveManager.instance.Load();
                    GameManager.instance.ExitMenuMode();
                }
            );
        });

        restButton.onClick.AddListener(() => {
            GameManager.instance.playerData.RestoreAll();
            GameManager.instance.ResetEnemySpawn();
            GameManager.instance.ExitMenuMode();
        });
        
        closeButton.onClick.AddListener(() => GameManager.instance.ExitMenuMode());
    }
}
