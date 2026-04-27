using UnityEngine;

public class TestDialogueInteractable : MonoBehaviour, IInteractable
{
    public string interactionName = "Test Interaction";
    public DialogueGraph dialogueGraph;

    public void Interact()
    {
        DialogueManager.instance.StartDialogue(dialogueGraph);
    }
}
