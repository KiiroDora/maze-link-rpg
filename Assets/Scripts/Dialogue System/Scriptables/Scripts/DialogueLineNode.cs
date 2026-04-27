using UnityEngine;

[CreateAssetMenu(menuName = "Dialogue/Nodes/Line")]
public class DialogueLineNode : DialogueNode
{
    [TextArea] public string text;
    public SpeakerData speaker;
    public Sprite leftCharacter;
    public Sprite rightCharacter;
    public Sprite cgImage;
    public bool showCG;
}