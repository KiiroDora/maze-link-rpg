using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Dialogue/Graph")]
public class DialogueGraph : ScriptableObject
{
    public DialogueNode entryNode;
    public List<DialogueNode> nodes = new();
}