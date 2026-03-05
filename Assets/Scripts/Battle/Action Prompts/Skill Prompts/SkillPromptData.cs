using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Skills/Skill Prompt Pattern")]
public class ActionPromptData : ScriptableObject  // object that holds all data for a skill action prompt pattern
{
    public List<PromptNode> nodes;  // a list of all circles in the prompt

    public float approachTime = 0.8f;  // the time window for the outer circle to shrink and match with the prompt circle
}

[System.Serializable]
public class PromptNode
{
    public Vector2 position;
    public float spawnTime;
}
