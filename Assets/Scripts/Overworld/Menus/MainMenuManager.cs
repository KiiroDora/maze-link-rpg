using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    public GameObject loadButtonPrefab;
    public GameObject buttonContainer;
    public SaveManager saveManager;
    public string startingSceneName = "MazeScene";

    void Start()
    {
        if (saveManager.CheckSaveFileExists())
        {
            GameObject loadButton = Instantiate(loadButtonPrefab, buttonContainer.transform);

            Button button = loadButton.GetComponent<Button>();
            button.onClick.AddListener(() => LoadGame());
        }
    }

    public void LoadGame()
    {
        saveManager.LoadInScene(startingSceneName);
    }

    public void NewGame()
    {
        SceneManager.LoadScene(startingSceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
