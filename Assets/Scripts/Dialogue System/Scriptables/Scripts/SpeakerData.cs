using UnityEngine;

public enum SpeakerSide
{
    Left,
    Right
}

[CreateAssetMenu(menuName = "Dialogue/Speaker")]
public class DialogueSpeaker : ScriptableObject
{
    public string speakerName;
    public Sprite portrait;
    public SpeakerSide side;
}