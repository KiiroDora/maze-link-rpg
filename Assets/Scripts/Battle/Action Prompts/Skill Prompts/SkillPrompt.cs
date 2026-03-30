using UnityEngine;

public class SkillPrompt : MonoBehaviour
{
    public float duration;  // how long the prompt will last
    public float timer;  // basic timer 


    public enum PromptHitType
    {
        PERFECT,
        GOOD,
        MISS
    }
}
