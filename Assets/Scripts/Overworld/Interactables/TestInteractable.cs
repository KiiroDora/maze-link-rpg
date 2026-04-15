using UnityEngine;

public class TestInteractable : MonoBehaviour, IInteractable
{
    public string interactionName = "Test Interaction";

    public void Interact()
    {
        Debug.Log("Looking at " + interactionName);
    }
}
