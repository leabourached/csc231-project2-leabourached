using UnityEngine;
using UnityEngine.InputSystem;

public class StoryInteraction : MonoBehaviour
{
    [Header("Interaction")]
    public GameObject interactionPrompt;
    public bool interactOnlyOnce = false;

    [Header("Dialogue")]
    public DialogueManager.DialogueLine[] dialogueLines;

    private bool playerNearby;
    private bool hasInteracted;

    private Vector3 originalPromptScale;

    private static StoryInteraction currentObject;

    private void Start()
    {
        originalPromptScale =
            interactionPrompt.transform.localScale;

        interactionPrompt.SetActive(false);
    }

    private void Update()
    {
        if (!playerNearby || currentObject != this)
            return;

        if (DialogueManager.Instance == null)
            return;

        bool canInteract =
            !DialogueManager.Instance.IsDialogueActive &&
            !(interactOnlyOnce && hasInteracted) &&
            Time.timeScale > 0f;

        interactionPrompt.SetActive(canInteract);

        if (!canInteract)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (dialogueLines == null ||
                dialogueLines.Length == 0)
                return;

            interactionPrompt.SetActive(false);

            DialogueManager.Instance.StartDialogue(dialogueLines);

            hasInteracted = true;
        }
    }

    private void LateUpdate()
    {
        if (playerNearby && currentObject == this)
        {
            Transform prompt = interactionPrompt.transform;

            prompt.rotation = Quaternion.identity;

            Vector3 scale = originalPromptScale;

            if (prompt.parent != null)
            {
                scale.x = Mathf.Abs(originalPromptScale.x) *
                    (prompt.parent.lossyScale.x < 0f ? -1f : 1f);
            }

            prompt.localScale = scale;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerNearby = true;
        currentObject = this;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerNearby = false;

        if (currentObject == this)
        {
            interactionPrompt.SetActive(false);
            currentObject = null;
        }
    }

    private void OnDisable()
    {
        if (currentObject == this)
        {
            if (interactionPrompt != null)
                interactionPrompt.SetActive(false);

            currentObject = null;
        }
    }
}