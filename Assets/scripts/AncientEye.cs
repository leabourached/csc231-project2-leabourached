using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AncientEye : MonoBehaviour
{
    [Header("Eye Sprites")]
    public Sprite[] openingFrames;

    [Header("Animation Settings")]
    public float openingFrameDuration = 0.25f;
    public float blinkFrameDuration = 0.1f;
    public float minBlinkInterval = 4f;
    public float maxBlinkInterval = 7f;

    private SpriteRenderer eyeRenderer;
    private Coroutine animationRoutine;
    private bool isOpen;
    private int currentFrame;

    private static bool hasAwakened;
    private static string awakenedScene;

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay()
    {
        ResetProgress();
    }

    public static void ResetProgress()
    {
        hasAwakened = false;
        awakenedScene = null;
    }

    void Awake()
    {
        eyeRenderer = GetComponent<SpriteRenderer>();

        if (openingFrames.Length == 0)
            return;

        ShowFrame(0);
    }

    void Start()
    {
        if (openingFrames.Length == 0)
            return;

        if (hasAwakened &&
            awakenedScene == gameObject.scene.path)
        {
            isOpen = true;
            ShowFrame(openingFrames.Length - 1);
            animationRoutine = StartCoroutine(BlinkLoop());
        }
    }

    public void OpenEye()
    {
        if (isOpen || openingFrames.Length == 0)
            return;

        hasAwakened = true;
        awakenedScene = gameObject.scene.path;
        isOpen = true;

        if (animationRoutine != null)
            StopCoroutine(animationRoutine);

        animationRoutine = StartCoroutine(OpenAndBlink());
    }

    public void CloseEye()
    {
        if (!isOpen || openingFrames.Length == 0)
            return;

        isOpen = false;

        if (animationRoutine != null)
            StopCoroutine(animationRoutine);

        animationRoutine = StartCoroutine(CloseAnimation());
    }

    private IEnumerator OpenAndBlink()
    {
        for (int i = currentFrame;
             i < openingFrames.Length; i++)
        {
            ShowFrame(i);
            yield return new WaitForSeconds(
                openingFrameDuration);
        }

        yield return BlinkLoop();
    }

    private IEnumerator BlinkLoop()
    {
        while (isOpen)
        {
            yield return new WaitForSeconds(
                Random.Range(
                    minBlinkInterval,
                    maxBlinkInterval));

            for (int i = openingFrames.Length - 2;
                 i >= 0; i--)
            {
                ShowFrame(i);
                yield return new WaitForSeconds(
                    blinkFrameDuration);
            }

            for (int i = 1;
                 i < openingFrames.Length; i++)
            {
                ShowFrame(i);
                yield return new WaitForSeconds(
                    blinkFrameDuration);
            }
        }
    }

    private IEnumerator CloseAnimation()
    {
        for (int i = currentFrame; i >= 0; i--)
        {
            ShowFrame(i);
            yield return new WaitForSeconds(
                openingFrameDuration);
        }

        animationRoutine = null;
    }

    private void ShowFrame(int index)
    {
        currentFrame = index;
        eyeRenderer.sprite = openingFrames[index];
    }
}