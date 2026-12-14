using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class DialogueBlur : MonoBehaviour
{
    public RawImage backgroundBlur;
    public Material blurMaterial;

    [Range(0, 10)]
    public float blurStrength = 4f;

    private RenderTexture capturedScreen;
    private RenderTexture blurredScreen;
    private Coroutine captureRoutine;

    private void OnEnable()
    {
        backgroundBlur.enabled = false;

#if UNITY_WEBGL && !UNITY_EDITOR
        backgroundBlur.uvRect = new Rect(0f, 0f, 1f, 1f);
#else
        backgroundBlur.uvRect = new Rect(0f, 1f, 1f, -1f);
#endif

        captureRoutine = StartCoroutine(CaptureBackground());
    }

    private IEnumerator CaptureBackground()
    {
        CanvasGroup group = GetComponent<CanvasGroup>();

        group.alpha = 0f;

        yield return new WaitForEndOfFrame();

        capturedScreen = new RenderTexture(
            Screen.width, Screen.height, 0,
            RenderTextureFormat.ARGB32
        );

        capturedScreen.Create();

        ScreenCapture.CaptureScreenshotIntoRenderTexture(
            capturedScreen
        );

        blurredScreen = new RenderTexture(
            Mathf.Max(1, Screen.width / 2),
            Mathf.Max(1, Screen.height / 2),
            0,
            RenderTextureFormat.ARGB32
        );

        blurredScreen.filterMode = FilterMode.Bilinear;
        blurredScreen.Create();

        blurMaterial.SetFloat("_BlurSize", blurStrength);

        Graphics.Blit(
            capturedScreen,
            blurredScreen,
            blurMaterial
        );

        backgroundBlur.texture = blurredScreen;
        backgroundBlur.enabled = true;

        group.alpha = 1f;
        captureRoutine = null;
    }

    private void OnDisable()
    {
        if (captureRoutine != null)
        {
            StopCoroutine(captureRoutine);
            captureRoutine = null;
        }

        backgroundBlur.texture = null;
        backgroundBlur.enabled = false;

        CanvasGroup group = GetComponent<CanvasGroup>();

        if (group != null)
            group.alpha = 1f;

        if (capturedScreen != null)
        {
            capturedScreen.Release();
            Destroy(capturedScreen);
            capturedScreen = null;
        }

        if (blurredScreen != null)
        {
            blurredScreen.Release();
            Destroy(blurredScreen);
            blurredScreen = null;
        }
    }
}