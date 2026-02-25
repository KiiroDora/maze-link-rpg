using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class BattleMessage : MonoBehaviour
{
    public static BattleMessage instance;

    public TextMeshProUGUI messageText;  // the text element to be used
    public RectTransform rectTransform;  // transform of the text

    public float slideTime = 0.35f;  // how long it will take for text to slide in
    public float holdTime = 1.0f;  // how long text stays on screen

    private Queue<string> messageQueue = new();
    private bool isPlaying;

    private float offscreenRight;
    private float offscreenLeft;
    private float centerX = 0f;


    void Awake()  // singleton
    {
        if (instance != null && instance != this)  // singleton
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
    }

    void Start()
    {
        RectTransform canvasRect = GetComponentInParent<Canvas>().GetComponent<RectTransform>();
        float width = canvasRect.rect.width;  // take the canvas width
        offscreenRight = width * 1.5f;  // determine how far is offscreen for each side
        offscreenLeft = -width * 1.5f;

        // set position for rectTransform
        rectTransform.anchoredPosition = new Vector2(offscreenRight, rectTransform.anchoredPosition.y);  
    }

    public void Show(string message)
    {
        messageQueue.Enqueue(message);  // add message to queue

        if (!isPlaying)  // start executing the queue if the queue is not already being executed
        {
            StartCoroutine(PlayQueue());
        }
    }

    private IEnumerator PlayQueue()
    {
        isPlaying = true;  // block another PlayQueue coroutine from starting

        while (messageQueue.Count > 0)  // display and dequeue messages until queue is empty
        {
            string msg = messageQueue.Dequeue();
            messageText.text = msg;

            rectTransform.anchoredPosition = new Vector2(offscreenRight, rectTransform.anchoredPosition.y);  // reset position

            yield return Slide(offscreenRight, centerX);
            yield return new WaitForSeconds(holdTime);
            yield return Slide(centerX, offscreenLeft);
        }

        isPlaying = false;  
    }

    private IEnumerator Slide(float fromX, float toX)
    {
        float elapsed = 0f;
        float y = rectTransform.anchoredPosition.y;

        while (elapsed < slideTime)  // Lerps the position of the text for the given x coordinates for the given slideTime
        {
            elapsed += Time.deltaTime;
            float t = elapsed / slideTime;
            t = t * t * (3f - 2f * t);  // smoothstep easing
            float newX = Mathf.Lerp(fromX, toX, t);
            rectTransform.anchoredPosition = new Vector2(newX, y);
            yield return null;
        }

        rectTransform.anchoredPosition = new Vector2(toX, y);  // sets the position concretely
    }
}