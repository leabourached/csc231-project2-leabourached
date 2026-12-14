using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    public enum Emotion
    {
        Neutral,
        Happy,
        Surprised,
        Annoyed,
        Sad,
        Hurt,
        Determined,
        FatherNeutral,
        FatherHappy
    }

    [System.Serializable]
    public class DialogueLine
    {
        [TextArea(2, 5)]
        public string sentence;
        public Emotion emotion;
    }

    [Header("Dialogue UI")]
    public GameObject dialogueContainer;
    public Image dialoguePanel;
    public TMP_Text dialogueText;
    public Button continueButton;

    [Header("Fern Expressions")]
    public Sprite fernNeutral;
    public Sprite fernHappy;
    public Sprite fernSurprised;
    public Sprite fernAnnoyed;
    public Sprite fernSad;
    public Sprite fernHurt;
    public Sprite fernDetermined;

    [Header("Father Expressions")]
    public Sprite fatherNeutral;
    public Sprite fatherHappy;

    [Header("Dialogue Settings")]
    public float typingSpeed = 0.035f;

    [Header("Gameplay Scripts To Pause")]
    public MonoBehaviour[] scriptsToPause;

    [Header("Test Dialogue")]
    public bool testOnStart = false;
    public DialogueLine[] testDialogue;

    public bool IsDialogueActive { get; private set; }

    private DialogueLine[] currentDialogue;
    private int currentIndex;
    private bool isTyping;
    private Coroutine typingCoroutine;
    private float previousTimeScale;
    private bool[] previousScriptStates;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        dialogueContainer.SetActive(false);
        continueButton.onClick.AddListener(ContinueDialogue);

        if (testOnStart)
        {
            StartDialogue(testDialogue);
        }
    }

    private void Update()
    {
        if (!IsDialogueActive)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            ContinueDialogue();
        }
    }

    public void StartDialogue(DialogueLine[] lines)
    {
        if (IsDialogueActive || lines == null || lines.Length == 0)
            return;

        currentDialogue = lines;
        currentIndex = 0;
        IsDialogueActive = true;

        previousTimeScale = Time.timeScale;

        previousScriptStates = new bool[scriptsToPause.Length];

        for (int i = 0; i < scriptsToPause.Length; i++)
        {
            if (scriptsToPause[i] != null)
            {
                previousScriptStates[i] = scriptsToPause[i].enabled;
                scriptsToPause[i].enabled = false;
            }
        }

        Time.timeScale = 0f;

        dialogueContainer.SetActive(true);
        ShowCurrentLine();
    }

    private void ShowCurrentLine()
    {
        DialogueLine line = currentDialogue[currentIndex];

        dialoguePanel.sprite = GetEmotionSprite(line.emotion);

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeSentence(line.sentence));
    }

    private IEnumerator TypeSentence(string sentence)
    {
        isTyping = true;

        dialogueText.text = sentence;
        dialogueText.maxVisibleCharacters = 0;
        dialogueText.ForceMeshUpdate();

        int characterCount = dialogueText.textInfo.characterCount;

        for (int i = 1; i <= characterCount; i++)
        {
            dialogueText.maxVisibleCharacters = i;

            yield return new WaitForSecondsRealtime(typingSpeed);
        }

        isTyping = false;
        typingCoroutine = null;
    }

    public void ContinueDialogue()
    {
        if (!IsDialogueActive)
            return;

        if (isTyping)
        {
            if (typingCoroutine != null)
                StopCoroutine(typingCoroutine);

            dialogueText.maxVisibleCharacters = int.MaxValue;

            typingCoroutine = null;
            isTyping = false;
            return;
        }

        currentIndex++;

        if (currentIndex >= currentDialogue.Length)
        {
            EndDialogue();
        }
        else
        {
            ShowCurrentLine();
        }
    }

    public void EndDialogue()
    {
        if (!IsDialogueActive)
            return;

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = null;
        isTyping = false;
        IsDialogueActive = false;

        dialogueContainer.SetActive(false);

        for (int i = 0; i < scriptsToPause.Length; i++)
        {
            if (scriptsToPause[i] != null)
            {
                scriptsToPause[i].enabled = previousScriptStates[i];
            }
        }

        Time.timeScale = previousTimeScale;
    }

    private Sprite GetEmotionSprite(Emotion emotion)
    {
        switch (emotion)
        {
            case Emotion.Happy:
                return fernHappy;

            case Emotion.Surprised:
                return fernSurprised;

            case Emotion.Annoyed:
                return fernAnnoyed;

            case Emotion.Sad:
                return fernSad;

            case Emotion.Hurt:
                return fernHurt;

            case Emotion.Determined:
                return fernDetermined;

            case Emotion.FatherNeutral:
                return fatherNeutral;

            case Emotion.FatherHappy:
                return fatherHappy;

            default:
                return fernNeutral;
        }
    }

    private void OnDestroy()
    {
        if (IsDialogueActive)
            EndDialogue();

        if (continueButton != null)
            continueButton.onClick.RemoveListener(ContinueDialogue);

        if (Instance == this)
            Instance = null;
    }
}