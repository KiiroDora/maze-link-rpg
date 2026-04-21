using UnityEngine;

public class PatternInteractable : MonoBehaviour, IInteractable
{
    public ActionPromptData pattern;

    public virtual void Interact()
    {
        OverworldPromptManager.instance.StartPattern(pattern, OnPatternSuccess);
    }

    protected virtual void OnPatternSuccess()
    {
    }
}