using UnityEngine;

public class SaveInteractable : MonoBehaviour, IInteractable
{
    public string interactionName = "Save Interaction";
    public GameObject saveMenu;

    public void Interact()
    {
        GameManager.instance.EnterMenuMode();
        saveMenu.SetActive(true);
    }
}
