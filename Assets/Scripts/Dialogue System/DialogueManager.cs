using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager instance;

    public GameObject dialogueUI;
    public TMP_Text dialogueText;
    public TMP_Text speakerText;

    public float textSpeed = 30f;

    DialogueGraph currentGraph;
    int currentIndex;

    bool isTyping;
    bool skipRequested;

    Coroutine typingCoroutine;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
    }

    void Update()
    {
        if (!dialogueUI.activeSelf)
        {
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (isTyping)
            {
                skipRequested = true;
            }
            else
            {
                Proceed();
            }
        }
    }

    public void StartDialogue(DialogueGraph graph)
    {
        if (graph == null || graph.nodes == null || graph.nodes.Count == 0)
        {
            return;
        }

        Time.timeScale = 0f;

        dialogueUI.SetActive(true);

        currentGraph = graph;
        currentIndex = 0;

        ProcessNode();
    }

    void ProcessNode()
    {
        if (currentGraph == null || currentIndex >= currentGraph.nodes.Count)
        {
            EndDialogue();
            return;
        }

        DialogueNode node = currentGraph.nodes[currentIndex];

        if (node is DialogueLineNode lineNode)
        {
            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
            }

            speakerText.text = lineNode.speaker != null ? lineNode.speaker.speakerName : "";  // ternary operator to set speaker name
            typingCoroutine = StartCoroutine(TypeText(lineNode.text));
        }
        else if (node is DialogueEndNode)
        {
            EndDialogue();
        }
    }

    IEnumerator TypeText(string fullText)
    {
        isTyping = true;
        skipRequested = false;

        dialogueText.text = "";
        int index = 0;

        while (index < fullText.Length)
        {
            if (skipRequested)
            {
                dialogueText.text = fullText;
                break;
            }

            dialogueText.text += fullText[index];
            index++;

            float timer = 0f;
            float delay = 1f / textSpeed;

            while (timer < delay)
            {
                timer += Time.unscaledDeltaTime;
                yield return null;
            }
        }

        isTyping = false;
    }

    void Proceed()
    {
        currentIndex++;
        ProcessNode();
    }

    void EndDialogue()
    {
        Time.timeScale = 1f;

        dialogueUI.SetActive(false);

        currentGraph = null;
    }
}