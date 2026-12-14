using UnityEngine;

public class FinalDescentTrigger : MonoBehaviour
{
    public int requiredShrines = 4;

    public DialogueManager.DialogueLine[] dialogueLines;

    private bool triggered = false;

    private void OnTriggerStay2D(Collider2D other)
    {
        if (triggered)
            return;

        if (!other.CompareTag("Player"))
            return;

        if (ShrineCheckpoint.UnlockedCount < requiredShrines)
            return;

        if (DialogueManager.Instance == null)
            return;

        if (DialogueManager.Instance.IsDialogueActive)
            return;

        if (dialogueLines == null || dialogueLines.Length == 0)
            return;

        triggered = true;

        DialogueManager.Instance.StartDialogue(dialogueLines);
    }
}