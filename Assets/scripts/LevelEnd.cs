using System.Collections;
using UnityEngine;
using TMPro;

public class LevelEnd : MonoBehaviour
{
    [Header("Level Progress")]
    public int currentLevelNumber = 1;

    [Header("Victory UI")]
    [SerializeField] private GameObject levelCompletePanel;
    [SerializeField] private TMP_Text requirementMessage;

    [Header("Ending Dialogue")]
    public DialogueManager.DialogueLine[] endingDialogue;

    private ShrineCheckpoint[] shrines;
    private bool levelCompleted;

    private void Start()
    {
        shrines = FindObjectsByType<ShrineCheckpoint>(
            FindObjectsSortMode.None
        );

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);

        if (requirementMessage != null)
            requirementMessage.gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        CheckVictory(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        CheckVictory(other);
    }

    private void CheckVictory(Collider2D other)
    {
        if (levelCompleted)
            return;

        PlayerHealth player =
            other.GetComponentInParent<PlayerHealth>();

        if (player == null || player.IsDead)
            return;

        int unlocked = 0;

        foreach (ShrineCheckpoint shrine in shrines)
        {
            if (shrine.IsUnlocked)
                unlocked++;
        }

        if (shrines.Length == 0 || unlocked < shrines.Length)
        {
            if (requirementMessage != null)
            {
                requirementMessage.text =
                    "Restore all shrines before leaving!\n" +
                    unlocked + "/" + shrines.Length +
                    " shrines restored";

                requirementMessage.gameObject.SetActive(true);
            }

            return;
        }

        if (DialogueManager.Instance != null &&
            DialogueManager.Instance.IsDialogueActive)
            return;

        levelCompleted = true;

        StartCoroutine(CompleteLevel(player));
    }

    private IEnumerator CompleteLevel(PlayerHealth player)
    {
        PlayerController controller =
            player.GetComponent<PlayerController>();

        if (controller != null)
        {
            controller.CancelAttack();
            controller.enabled = false;
        }

        Rigidbody2D body =
            player.GetComponent<Rigidbody2D>();

        if (body != null)
            body.linearVelocity = Vector2.zero;

        if (requirementMessage != null)
            requirementMessage.gameObject.SetActive(false);

        DialogueManager dialogue = DialogueManager.Instance;

        if (dialogue != null &&
            endingDialogue != null &&
            endingDialogue.Length > 0)
        {
            dialogue.StartDialogue(endingDialogue);

            yield return new WaitUntil(
                () => !dialogue.IsDialogueActive
            );
        }

        if (controller != null)
            controller.enabled = false;

        if (body != null)
            body.linearVelocity = Vector2.zero;

        SaveLevelProgress();

        AudioManager.Instance?.PlayVictory();

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(true);

        Debug.Log("LEVEL COMPLETE!");

        Time.timeScale = 0f;
    }

    private void SaveLevelProgress()
    {
        int level = Mathf.Clamp(currentLevelNumber, 1, 3);

        PlayerPrefs.SetInt(
            "LevelCompleted_" + level, 1
        );

        int highestUnlocked =
            PlayerPrefs.GetInt("HighestUnlockedLevel", 1);

        int nextLevel = Mathf.Min(level + 1, 3);

        PlayerPrefs.SetInt(
            "HighestUnlockedLevel",
            Mathf.Max(highestUnlocked, nextLevel)
        );

        PlayerPrefs.Save();

        Debug.Log("Level " + level + " progress saved!");
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerHealth>() != null)
        {
            if (requirementMessage != null)
                requirementMessage.gameObject.SetActive(false);
        }
    }
}