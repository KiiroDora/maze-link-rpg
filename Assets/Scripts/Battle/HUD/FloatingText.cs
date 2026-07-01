using UnityEngine;
using TMPro;
using System;

public class FloatingText : MonoBehaviour
{
    public TMP_Text text;
    public float moveSpeed = 50f;
    public float lifetime = 1f;

    public Color healColor;
    public Color damageColor;
    public Color missColor;

    RectTransform rectTransform;

    float timer;

    void Awake()
    {
        if (text == null)
            text = GetComponentInChildren<TMP_Text>();
    }

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void Initialize(string value, bool isHeal = false, bool isMiss = false)
    {
        text.text = value;
        if ((int.TryParse(value, out int result) && result <= 0) || isMiss)
        {
            text.color = missColor;
            return;
        }

        if (isHeal)
        {
            text.color = healColor;
        }
        else
        {
            text.color = damageColor;
        }
    }

    void Update()
    {
        if (text == null) 
        {
            return;
        }

        timer += Time.deltaTime;

        rectTransform.anchoredPosition += moveSpeed * Time.deltaTime * Vector2.up;

        float alpha = 1f - (timer / lifetime);
        text.color = new Color (text.color.r, text.color.g, text.color.b, alpha);

        if (timer >= lifetime)
        {
            Destroy(gameObject);
        }
    }
}