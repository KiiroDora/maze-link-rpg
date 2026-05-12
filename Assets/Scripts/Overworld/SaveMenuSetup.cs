using UnityEngine;
using UnityEngine.UI;

public class SaveMenuSetup : MonoBehaviour
{
    public Button saveButton;
    public Button loadButton;


    void Start()
    {
        saveButton.onClick.AddListener(() => SaveManager.instance.Save());
        loadButton.onClick.AddListener(() => SaveManager.instance.Load());
    }
}
