using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelIntro : MonoBehaviour
{
    [Header("UI References")]
    public CanvasGroup introGroup;

    [Header("Player")]
    public PlayerController playerController;

    [Header("Timing")]
    public float holdDuration = 2.5f;
    public float fadeDuration = 1.5f;

    [Header("Opening Dialogue")]
    public DialogueManager.DialogueLine[] openingDialogue;

    private static string respawningScene;

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay()
    {
        respawningScene = null;
    }

    public static void SkipIntroOnRespawn()
    {
        respawningScene =
            SceneManager.GetActiveScene().path;
    }

    private IEnumerator Start()
    {
        string currentScene = gameObject.scene.path;

        bool isRespawning =
            respawningScene == currentScene;

        // Consume the respawn flag.
        respawningScene = null;

        if (isRespawning)
        {
            introGroup.alpha = 0f;
            introGroup.blocksRaycasts = false;
            introGroup.gameObject.SetActive(false);

            yield break;
        }

        introGroup.alpha = 1f;
        introGroup.blocksRaycasts = true;

        if (playerController != null)
            playerController.enabled = false;

        // Allow other scene scripts to initialize.
        yield return null;

        Time.timeScale = 0f;

        yield return new WaitForSecondsRealtime(
            holdDuration);

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            introGroup.alpha = Mathf.Lerp(
                1f, 0f, elapsed / fadeDuration);

            yield return null;
        }

        introGroup.alpha = 0f;
        introGroup.blocksRaycasts = false;
        introGroup.gameObject.SetActive(false);

        Time.timeScale = 1f;

        if (playerController != null)
            playerController.enabled = true;

        if (DialogueManager.Instance != null &&
            openingDialogue != null &&
            openingDialogue.Length > 0)
        {
            DialogueManager.Instance.StartDialogue(
                openingDialogue);
        }
    }
}