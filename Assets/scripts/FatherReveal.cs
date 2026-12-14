using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Events;
using System.Collections;

public class FatherReveal : MonoBehaviour
{
    [Header("Father")]
    public Sprite[] idleFrames;
    public float frameDuration = 0.25f;
    public Vector2 fatherOffset = new Vector2(-2f, 0f);
    public float fatherScale = 1f;
    public bool flipX = false;
    public int sortingOrder = 20;

    [Header("Golden Glow")]
    public Color glowColor = new Color(1f, 0.82f, 0.54f);
    public float glowRadius = 3f;
    public float peakIntensity = 4f;
    public float finalIntensity = 0.7f;

    [Header("Eye")]
    public Light2D eyeLight;

    [Header("Reveal Timing")]
    public float glowDuration = 1.5f;
    public float revealDuration = 2f;

    [Header("Events")]
    public UnityEvent onRevealFinished;

    private SpriteRenderer fatherRenderer;
    private Light2D fatherGlow;
    private bool revealed;

    public void RevealFather()
    {
        if (revealed)
            return;

        if (idleFrames == null || idleFrames.Length == 0)
        {
            Debug.LogError("Assign Father's idle sprites!");
            return;
        }

        revealed = true;
        StartCoroutine(RevealSequence());
    }

    private IEnumerator RevealSequence()
    {
        if (eyeLight != null)
            eyeLight.enabled = false;

        GameObject father = new GameObject("Father");

        father.transform.position =
            transform.position + (Vector3)fatherOffset;

        father.transform.localScale =
            Vector3.one * fatherScale;

        fatherRenderer = father.AddComponent<SpriteRenderer>();
        fatherRenderer.sprite = idleFrames[0];
        fatherRenderer.sortingOrder = sortingOrder;
        fatherRenderer.flipX = flipX;

        fatherRenderer.color = new Color(1f, 1f, 1f, 0f);

        GameObject glow = new GameObject("FatherGlow");
        glow.transform.SetParent(father.transform);
        glow.transform.localPosition = Vector3.zero;

        fatherGlow = glow.AddComponent<Light2D>();

        fatherGlow.lightType = Light2D.LightType.Point;
        fatherGlow.color = glowColor;
        fatherGlow.intensity = 0f;

        fatherGlow.pointLightInnerRadius = 0.5f;
        fatherGlow.pointLightOuterRadius = glowRadius;

        fatherGlow.pointLightInnerAngle = 360f;
        fatherGlow.pointLightOuterAngle = 360f;

        // Golden light appears first.
        float timer = 0f;

        while (timer < glowDuration)
        {
            timer += Time.deltaTime;

            fatherGlow.intensity = Mathf.Lerp(
                0f,
                peakIntensity,
                Mathf.Clamp01(timer / glowDuration)
            );

            yield return null;
        }

        StartCoroutine(AnimateFather());

        // Father gradually becomes visible.
        timer = 0f;

        while (timer < revealDuration)
        {
            timer += Time.deltaTime;

            float progress = Mathf.Clamp01(
                timer / revealDuration
            );

            fatherRenderer.color =
                new Color(1f, 1f, 1f, progress);

            fatherGlow.intensity = Mathf.Lerp(
                peakIntensity,
                finalIntensity,
                progress
            );

            yield return null;
        }

        fatherRenderer.color = Color.white;
        fatherGlow.intensity = finalIntensity;

        yield return new WaitForSeconds(0.5f);

        onRevealFinished?.Invoke();
    }

    private IEnumerator AnimateFather()
    {
        int frame = 0;

        while (fatherRenderer != null)
        {
            fatherRenderer.sprite = idleFrames[frame];

            frame = (frame + 1) % idleFrames.Length;

            yield return new WaitForSeconds(frameDuration);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Vector3 position =
            transform.position + (Vector3)fatherOffset;

        Gizmos.DrawWireSphere(position, 0.3f);
        Gizmos.DrawWireSphere(position, glowRadius);
    }
}