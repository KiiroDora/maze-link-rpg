using UnityEngine;

public class SkillPrompt : MonoBehaviour
{
    public float duration;  // how long the prompt will last
    public float timer;  // basic timer 

    public bool showResultText;  // whether to show damage/heal text or not
    public GameObject floatingTextPrefab;  // prefab for the text

    protected void SpawnResultText(PromptHitType result)
    {
        if (floatingTextPrefab == null) 
        {
            return;
        }

        GameObject obj = Instantiate(floatingTextPrefab, transform.parent);

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchoredPosition = ((RectTransform)transform).anchoredPosition;

        FloatingText ft = obj.GetComponent<FloatingText>();

        if (result == PromptHitType.MISS)
        {
            ft.Initialize("MISS");
        }
        else
        {
            ft.Initialize("HIT");
        }
    }

    public enum PromptHitType
    {
        PERFECT,
        GOOD,
        MISS
    }
}
