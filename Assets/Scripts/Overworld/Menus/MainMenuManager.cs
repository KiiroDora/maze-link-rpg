using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    public GameObject loadButtonPrefab;
    public GameObject buttonContainer;
    public string startingSceneName = "MazeScene";

    void Start()
    {
        if (SaveManager.instance.CheckSaveFileExists())
        {
            GameObject loadButton = Instantiate(loadButtonPrefab, buttonContainer.transform);

            Button button = loadButton.GetComponent<Button>();
            button.onClick.AddListener(() => LoadGame());
        }
    }

    public void LoadGame()  // TODO: edit to match regular load function
    {
        SceneTransitionManager.instance.LoadSceneWithCallback(startingSceneName, () => { 
            GameManager.instance.ExitMenuMode();
            SaveManager.instance.Load();
        });
    }

    public void NewGame()
    {
        SaveManager.instance.Reset();
        SceneTransitionManager.instance.LoadSceneWithCallback(startingSceneName, () => GameManager.instance.ExitMenuMode());
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
