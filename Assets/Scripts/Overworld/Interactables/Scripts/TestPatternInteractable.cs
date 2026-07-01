using UnityEngine;

public class TestPatternInteractable : PatternInteractable
{
    protected override void OnPatternSuccess()
    {
        Debug.Log("Pattern completed successfully");
    }
}