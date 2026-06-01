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
            SaveManager.instance.Load();
            GameManager.instance.ExitMenuMode();
        });

        restButton.onClick.AddListener(() => {
            GameManager.instance.playerData.RestoreAll();
            GameManager.instance.ResetEnemySpawn();
            GameManager.instance.ExitMenuMode();
        });
        
        closeButton.onClick.AddListener(() => GameManager.instance.ExitMenuMode());
    }
}
