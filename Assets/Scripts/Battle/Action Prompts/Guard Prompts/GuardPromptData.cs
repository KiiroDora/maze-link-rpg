using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Skills/Guard Prompt Pattern")]
public class GuardPromptData : ScriptableObject  // same structure as skill prompt
{
    public List<GuardNode> nodes;
    public GuardNode currentNode;
}

[System.Serializable]
public class GuardNode
{
    public float spawnTime;
    public float duration = 0.5f;  // the time window for interaction
    public int requiredHits;  // only for balloon
    
    public int basePower = 1;  // base damage/heal/effectiveness of enemy attack

    public Transform nodeTransform;  // transform of gameobject, used for scaling

    public GuardNodeType type;
}

public enum GuardNodeType
{
    ANY,
    LEFT,
    RIGHT,
    BALLOON
}
