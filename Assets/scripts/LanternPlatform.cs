using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(BoxCollider2D))]
public class LanternPlatform : MonoBehaviour
{
    [Header("Activation")]
    [SerializeField] private float activeDuration = 8f;

    [Header("Platform Visual")]
    [SerializeField] private SpriteRenderer platformVisual;

    [Header("Magical Fade Effect")]
    [SerializeField] private float warningDuration = 3f;

    [SerializeField] private float pulseSpeed = 1.5f;

    [SerializeField] private float finalPulseSpeed = 3f;

    [Range(0f, 1f)]
    [SerializeField] private float minimumOpacity = 0.35f;

    [SerializeField]
    private Color glowColor =
        new Color(1f, 0.85f, 0.55f, 1f);

    private BoxCollider2D platformCollider;
    private Coroutine activationRoutine;

    private Color originalColor = Color.white;

    private static HashSet<LanternPlatform> platforms =
        new HashSet<LanternPlatform>();

    public bool IsActivated { get; private set; }

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetPlatforms()
    {
        platforms.Clear();
    }

    private void Awake()
    {
        platformCollider = GetComponent<BoxCollider2D>();

        if (platformVisual == null)
            platformVisual =
                GetComponentInChildren<SpriteRenderer>(true);

        if (platformVisual != null)
            originalColor = platformVisual.color;

        SetPlatformActive(false);
    }

    private void OnEnable()
    {
        platforms.Add(this);
    }

    private void OnDisable()
    {
        platforms.Remove(this);

        if (activationRoutine != null)
        {
            StopCoroutine(activationRoutine);
            activationRoutine = null;
        }

        if (platformCollider != null)
            SetPlatformActive(false);
    }

    public static void ActivateNearby(
        Vector2 origin, float range)
    {
        foreach (LanternPlatform platform in platforms)
        {
            if (platform == null)
                continue;

            Vector2 center =
                platform.transform.TransformPoint(
                    platform.platformCollider.offset
                );

            float distance =
                Vector2.Distance(origin, center);

            if (distance <= range)
                platform.Activate();
        }
    }

    public void Activate()
    {
        if (activationRoutine != null)
            StopCoroutine(activationRoutine);

        activationRoutine =
            StartCoroutine(ActivationSequence());
    }

    private IEnumerator ActivationSequence()
    {
        SetPlatformActive(true);

        Debug.Log("Lantern platform activated!");

        float duration = Mathf.Max(0.01f, activeDuration);

        float warning = Mathf.Clamp(
            warningDuration, 0f, duration
        );

        float stableDuration = duration - warning;

        yield return new WaitForSeconds(stableDuration);

        float elapsed = 0f;
        float phase = 0f;

        while (elapsed < warning)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsed / warning
            );

            float speed = Mathf.Lerp(
                pulseSpeed,
                finalPulseSpeed,
                progress
            );

            phase += Time.deltaTime * speed * Mathf.PI * 2f;

            float pulse =
                (1f - Mathf.Cos(phase)) * 0.5f;

            if (platformVisual != null)
            {
                Color color = Color.Lerp(
                    originalColor,
                    glowColor,
                    pulse * 0.65f
                );

                float opacity = Mathf.Lerp(
                    1f,
                    minimumOpacity,
                    pulse
                );

                float finalFade = 1f -
                    Mathf.SmoothStep(
                        0f,
                        1f,
                        Mathf.InverseLerp(
                            0.7f, 1f, progress
                        )
                    );

                color.a =
                    originalColor.a *
                    opacity *
                    finalFade;

                platformVisual.color = color;
            }

            yield return null;
        }

        SetPlatformActive(false);

        activationRoutine = null;

        Debug.Log("Lantern platform deactivated!");
    }

    private void SetPlatformActive(bool active)
    {
        IsActivated = active;

        platformCollider.enabled = active;

        if (platformVisual != null)
        {
            platformVisual.color = originalColor;
            platformVisual.enabled = active;
        }
    }
}