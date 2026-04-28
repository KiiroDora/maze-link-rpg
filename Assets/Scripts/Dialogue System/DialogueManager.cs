using UnityEngine;
using TMPro;
using System.Collections;

public class DialogueManager : MonoBehaviour
{
    public GameObject dialogueUI;
    public TMP_Text dialogueText;
    public TMP_Text speakerText;
    public GameObject speakerPanel;

    public GameObject choicePanel;
    public Transform choiceContainer;
    public GameObject choiceButtonPrefab;

    public float textSpeed = 30f;

    DialogueGraph currentGraph;
    int currentIndex;

    bool isTyping;
    bool skipRequested;
    bool waitingForChoice;
    public bool IsRunning { get; private set; }

    Coroutine typingCoroutine;

    PlayerMovement playerMovement;
    PlayerInteraction playerInteraction;

    public DialogueViewController viewController;

    public static DialogueManager instance;


    void Awake()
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
        playerMovement = FindFirstObjectByType<PlayerMovement>();
        playerInteraction = FindFirstObjectByType<PlayerInteraction>();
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

        IsRunning = true;
        dialogueUI.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // stop player movement and interactions
        if (playerMovement != null) 
        {
            playerMovement.enabled = false;
        }

        if (playerInteraction != null)
        {
            playerInteraction.enabled = false;
        }

        currentGraph = graph;
        currentIndex = 0;

        ProcessNode();
    }

    void ProcessNode()
    {
        if (currentGraph == null)
        {
            EndDialogue();
            return;
        }

        if (currentIndex >= currentGraph.nodes.Count)
        {
            EndDialogue();
            return;
        }

        DialogueNode node = currentGraph.nodes[currentIndex];

        if (node is DialogueLineNode lineNode)
        {
            HideChoices();

            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
            }

            if (lineNode.speaker != null)
            {
                speakerText.text = lineNode.speaker.speakerName;
                speakerPanel.SetActive(true);
            }
            else
            {
                speakerText.text = "";
                speakerPanel.SetActive(false);
            }

            if (lineNode.hideLeftSpeaker)
            {
                viewController.leftPortrait.gameObject.SetActive(false);
            }

            if (lineNode.hideRightSpeaker)
            {
                viewController.rightPortrait.gameObject.SetActive(false);
            }

            if (lineNode.speaker != null)
            {
                viewController.ShowSpeaker(lineNode.speaker);
            }

            if (lineNode.hideCG)
            {
                viewController.HideCG();
            }
            else if (lineNode.showCG)
            {
                viewController.ShowCG(lineNode.cgImage);
            }

            typingCoroutine = StartCoroutine(TypeText(lineNode.text));
        }

        else if (node is DialogueChoiceNode choiceNode)
        {
            if (isTyping)
            {
                return;
            }

            ShowChoices(choiceNode);
        }

        else if (node is DialogueEventNode eventNode)
        {
            if (eventNode.dialogueEvent != null)
            {
                eventNode.dialogueEvent.Execute();
            }
            else
            {
                Debug.Log("Event is null.");
            }

            Proceed();
        }

        else if (node is DialogueEndNode)
        {
            EndDialogue();
        }
    }

    void ShowChoices(DialogueChoiceNode node)
    {
        waitingForChoice = true;
        choicePanel.SetActive(true);

        foreach (Transform child in choiceContainer)
        {
            Destroy(child.gameObject);
        }

        foreach (var choice in node.choices)
        {
            GameObject obj = Instantiate(choiceButtonPrefab, choiceContainer);

            TMP_Text text = obj.GetComponentInChildren<TMP_Text>();
            text.text = choice.text;

            obj.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(() =>
            {
                SelectChoice(choice);
            });
        }
    }

    void HideChoices()
    {
        choicePanel.SetActive(false);
    }

    void SelectChoice(DialogueChoice choice)
    {
        HideChoices();

        waitingForChoice = false;

        if (choice.nextNode != null)
        {
            int nextIndex = currentGraph.nodes.IndexOf(choice.nextNode);

            if (nextIndex != -1)
            {
                currentIndex = nextIndex;
            }
            else
            {
                EndDialogue();
                return;
            }
        }
        else
        {
            EndDialogue();
            return;
        }

        ProcessNode();
    }

    IEnumerator TypeText(string fullText)
    {
        isTyping = true;
        skipRequested = false;

        dialogueText.text = fullText;
        dialogueText.maxVisibleCharacters = 0;

        yield return null;
        Canvas.ForceUpdateCanvases();
        dialogueText.ForceMeshUpdate();

        int totalChars = dialogueText.textInfo.characterCount;
        int visibleCount = 0;

        while (visibleCount < totalChars)
        {
            if (skipRequested)
            {
                dialogueText.maxVisibleCharacters = totalChars;
                break;
            }

            visibleCount++;
            dialogueText.maxVisibleCharacters = visibleCount;

            yield return new WaitForSecondsRealtime(1f/textSpeed);
        }

        isTyping = false;
    }

    void Proceed()
    {
        if (isTyping || waitingForChoice)
        {
            return;
        }

        DialogueNode currentNode = currentGraph.nodes[currentIndex];

        if (currentNode.nextNode != null)
        {
            int nextIndex = currentGraph.nodes.IndexOf(currentNode.nextNode);

            if (nextIndex != -1)
            {
                currentIndex = nextIndex;
            }
            else
            {
                EndDialogue();
                return;
            }
        }
        else
        {
            currentIndex++;
        }

        ProcessNode();
    }

    public void EndDialogue()
    {
        // restore player movement and interactions
        if (playerMovement != null)
        {
            playerMovement.enabled = true;
        }

        if (playerInteraction != null)
        {
            playerInteraction.enabled = true;
        }

        viewController.HideCG();
        viewController.leftPortrait.gameObject.SetActive(false);
        viewController.rightPortrait.gameObject.SetActive(false);

        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        IsRunning = false;
        dialogueUI.SetActive(false);
        currentGraph = null;
    }
}