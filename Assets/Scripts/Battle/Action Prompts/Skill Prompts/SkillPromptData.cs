using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Skills/Skill Prompt Pattern")]
public class ActionPromptData : ScriptableObject  // object that holds all data for a skill action prompt pattern
{
    public List<PromptNode> nodes;  // a list of all circles in the prompt
    public PromptNode currentNode;
}


public enum PromptNodeType { TAP, SLIDE, SPIN }

[System.Serializable]
public class PromptNode
{
    public PromptNodeType type;

    public Vector2 position;
    public float spawnTime;
    public float duration = 0.8f;  // the time window for interaction

    public int basePower = 1;  // base damage/heal/effectiveness
    
    public Vector2 endPosition;  // for slide inputs
    public float requiredSpin = 720f;  // for spin inputs
}
