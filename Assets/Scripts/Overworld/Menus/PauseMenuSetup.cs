using UnityEngine;
using UnityEngine.UI;

public class PauseMenuSetup : MonoBehaviour
{
    public Button mainMenuButton;


    void Start()
    {
        mainMenuButton.onClick.AddListener(() => {
            SceneTransitionManager.instance.LoadScene("MainMenu");
        });
    }
}
