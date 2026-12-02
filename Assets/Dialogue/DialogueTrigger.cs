
using System.Collections.Generic;
using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    [Header("Conversation")]
    public DialogueManager.DialogueLine[] dialogueLines;

    [Header("Settings")]
    public bool triggerOnlyOnce = true;

    private static HashSet<string> completedTriggers =
        new HashSet<string>();

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnGameStart()
    {
        completedTriggers.Clear();
    }

    private string TriggerID
    {
        get
        {
            return gameObject.scene.name + "_" + gameObject.name;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (triggerOnlyOnce &&
            completedTriggers.Contains(TriggerID))
            return;

        if (DialogueManager.Instance == null)
            return;

        if (DialogueManager.Instance.IsDialogueActive)
            return;

        if (dialogueLines == null || dialogueLines.Length == 0)
            return;

        DialogueManager.Instance.StartDialogue(dialogueLines);

        if (triggerOnlyOnce)
        {
            completedTriggers.Add(TriggerID);
        }
    }

    public static void ResetAllTriggers()
    {
        completedTriggers.Clear();
    }
}
