using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Dialogue/Nodes/Choice Node")]
public class DialogueChoiceNode : DialogueNode
{
    public List<DialogueChoice> choices;
}

[System.Serializable]
public class DialogueChoice
{
    public string text;
    public DialogueNode nextNode;
}