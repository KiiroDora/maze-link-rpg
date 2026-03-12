using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Skills/Guard Prompt Pattern")]
public class GuardPromptData : ScriptableObject  // same structure as skill prompt
{
    public List<GuardNode> nodes;
}

[System.Serializable]
public class GuardNode
{
    public Vector2 position;
    public float spawnTime;
    public float interactionTime = 0.5f;  // the time window for interaction
}
