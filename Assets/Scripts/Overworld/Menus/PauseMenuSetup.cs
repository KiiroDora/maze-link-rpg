using UnityEngine;
using UnityEngine.UI;

public class PauseMenuSetup : MonoBehaviour
{
    public Button mainMenuButton;
    public Button returnButton;

    void Start()
    {
        mainMenuButton.onClick.AddListener(() => {
            SceneTransitionManager.instance.LoadScene("MainMenu");
        });

        returnButton.onClick.AddListener(() =>
        {
            GameManager.instance.ExitMenuMode();
        });
    }
}
