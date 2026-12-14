using UnityEngine;
using System.Collections;

public class BossEnding : MonoBehaviour
{
    [Header("References")]
    public PlayerHealth player;
    public BossHealthUI bossHealthUI;
    public GameObject victoryPanel;

    private bool endingStarted;

    public void StartEnding()
    {
        if (endingStarted)
            return;

        endingStarted = true;
        StartCoroutine(EndingSequence());
    }

    private IEnumerator EndingSequence()
    {
        if (bossHealthUI != null)
            bossHealthUI.HideBar();

        PlayerController controller = null;
        Rigidbody2D body = null;

        if (player != null)
        {
            controller = player.GetComponent<PlayerController>();
            body = player.GetComponent<Rigidbody2D>();
        }

        if (controller != null)
        {
            controller.CancelAttack();
            controller.enabled = false;
        }

        if (body != null)
            body.linearVelocity = Vector2.zero;

        if (player != null)
        {
            Animator anim = player.GetComponent<Animator>();

            if (anim != null)
                anim.SetFloat("Speed", 0f);
        }

        DialogueManager.DialogueLine[] dialogue =
        {
            Line(
                "Father...? Is it really you?",
                DialogueManager.Emotion.Surprised
            ),

            Line(
                "Fern? My little flame... You've come so far.",
                DialogueManager.Emotion.FatherNeutral
            ),

            Line(
                "I thought I'd lost you forever. What happened?",
                DialogueManager.Emotion.Sad
            ),

            Line(
                "I believed I could stop the Ancient Hunger alone. Instead, it imprisoned me within the Heart and weakened the seal.",
                DialogueManager.Emotion.FatherNeutral
            ),

            Line(
                "The Pyrkas helped me restore the shrines. I couldn't have done it without them.",
                DialogueManager.Emotion.Neutral
            ),

            Line(
                "They sensed the kindness in your heart, Fern. They chose to follow you.",
                DialogueManager.Emotion.FatherHappy
            ),

            Line(
                "You have learned something I had forgotten. Being brave doesn't mean facing the darkness alone.",
                DialogueManager.Emotion.FatherHappy
            ),

            Line(
                "Can we finally go home?",
                DialogueManager.Emotion.Happy
            ),

            Line(
                "Yes, little flame. Let's go home.",
                DialogueManager.Emotion.FatherHappy
            )
        };

        if (DialogueManager.Instance != null)
        {
            yield return new WaitUntil(
                () => !DialogueManager.Instance.IsDialogueActive
            );

            DialogueManager.Instance.StartDialogue(dialogue);

            yield return new WaitUntil(
                () => !DialogueManager.Instance.IsDialogueActive
            );
        }

        if (controller != null)
            controller.enabled = false;

        if (body != null)
            body.linearVelocity = Vector2.zero;

        PlayerPrefs.SetInt("LevelCompleted_3", 1);
        PlayerPrefs.SetInt("HighestUnlockedLevel", 3);
        PlayerPrefs.Save();

        AudioManager.Instance?.PlayVictory();

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
            Time.timeScale = 0f;
        }
        else
        {
            Debug.LogError("Assign the final victory panel!");
        }
    }

    private DialogueManager.DialogueLine Line(
        string sentence,
        DialogueManager.Emotion emotion)
    {
        return new DialogueManager.DialogueLine
        {
            sentence = sentence,
            emotion = emotion
        };
    }
}