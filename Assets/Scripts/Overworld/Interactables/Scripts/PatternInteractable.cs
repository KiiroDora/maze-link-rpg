using UnityEngine;

public class PatternInteractable : MonoBehaviour, IInteractable
{
    public ActionPromptData pattern;

    public virtual void Interact()
    {
        OverworldPromptManager.instance.StartPattern(pattern, OnPatternSuccess, OnPatternFailure);
    }

    protected virtual void OnPatternSuccess()
    {
    }

    protected virtual void OnPatternFailure()
    {
    }
}