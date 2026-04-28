using UnityEngine;

[CreateAssetMenu(menuName = "Dialogue/Line Node")]
public class DialogueLineNode : DialogueNode
{
    [TextArea] public string text;
    public DialogueSpeaker speaker;

    public bool showCG;
    public Sprite cgImage;

    public bool hideCG;

    public bool hideLeftSpeaker;
    public bool hideRightSpeaker;
}