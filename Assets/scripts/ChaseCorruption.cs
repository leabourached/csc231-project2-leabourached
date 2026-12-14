using UnityEngine;
using System.Collections.Generic;

[DefaultExecutionOrder(100)]
[RequireComponent(typeof(BoxCollider2D))]
public class ChaseCorruption : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CameraFollow cameraFollow;
    [SerializeField] private PlayerHealth player;
    [SerializeField] private GameObject corruptionVisual;

    [Header("Corruption Settings")]
    [SerializeField] private float screenInset = 1f;

    [Header("Root Animation")]
    [SerializeField] private SpriteRenderer rootRenderer;
    [SerializeField] private Sprite[] rootFrames;
    [SerializeField] private float frameDuration = 0.15f;

    [Header("Vertical Repetition")]
    [Range(0f, 0.4f)]
    [SerializeField] private float verticalOverlap = 0.08f;

    [SerializeField] private int extraCopies = 1;

    private Camera chaseCamera;
    private BoxCollider2D killCollider;

    private bool isActive;

    private int currentFrame = 0;
    private int animationDirection = 1;
    private float animationTimer = 0f;

    private readonly List<SpriteRenderer> rootCopies =
        new List<SpriteRenderer>();

    private float originalVisualY;
    private float tileHeight;

    private void Awake()
    {
        killCollider = GetComponent<BoxCollider2D>();
        killCollider.isTrigger = true;

        if (rootRenderer == null &&
            corruptionVisual != null)
        {
            rootRenderer =
                corruptionVisual.GetComponent<SpriteRenderer>();
        }

        if (rootRenderer != null)
        {
            originalVisualY =
                rootRenderer.transform.localPosition.y;
        }

        ResetAnimation();
        SetCorruptionActive(false);
    }

    private void Start()
    {
        if (cameraFollow == null)
            cameraFollow =
                FindFirstObjectByType<CameraFollow>();

        if (player == null)
            player =
                FindFirstObjectByType<PlayerHealth>();

        if (cameraFollow != null)
            chaseCamera =
                cameraFollow.GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        if (cameraFollow == null ||
            chaseCamera == null ||
            player == null)
            return;

        if (!cameraFollow.IsChasing)
        {
            SetCorruptionActive(false);
            return;
        }

        if (player.IsDead || Time.timeScale == 0f)
            return;

        float cameraHalfWidth =
            chaseCamera.orthographicSize *
            chaseCamera.aspect;

        float leftEdge =
            chaseCamera.transform.position.x -
            cameraHalfWidth;

        float corruptionEdge =
            leftEdge + screenInset;

        float halfWidth =
            killCollider.size.x *
            Mathf.Abs(transform.lossyScale.x) / 2f;

        Vector3 position = transform.position;

        position.x =
            corruptionEdge -
            halfWidth -
            killCollider.offset.x *
            transform.lossyScale.x;

        transform.position = position;

        SetCorruptionActive(true);

        UpdateVerticalCopies();
        AnimateRoots();

        if (cameraFollow.IsChaseGracePeriod)
            return;

        if (player.transform.position.x <= corruptionEdge)
        {
            player.Kill();
        }
    }

    private void UpdateVerticalCopies()
    {
        if (rootRenderer == null ||
            rootRenderer.sprite == null)
            return;

        // Measure one root sprite in world units.
        float spriteHeight =
            rootRenderer.sprite.bounds.size.y *
            Mathf.Abs(
                rootRenderer.transform.lossyScale.y
            );

        tileHeight = Mathf.Max(
            0.01f,
            spriteHeight * (1f - verticalOverlap)
        );

        float cameraHeight =
            chaseCamera.orthographicSize * 2f;

        int copiesEachSide =
            Mathf.CeilToInt(
                cameraHeight / (2f * tileHeight)
            ) + Mathf.Max(1, extraCopies);

        int requiredCopies = copiesEachSide * 2;

        // Create additional copies only when needed.
        while (rootCopies.Count < requiredCopies)
        {
            CreateRootCopy();
        }

        // Keep the pattern aligned vertically as
        // the camera follows Fern up and down.
        float baseY = transform.TransformPoint(
            new Vector3(0f, originalVisualY, 0f)
        ).y;

        float cameraY =
            chaseCamera.transform.position.y;

        float centerY =
            baseY +
            Mathf.Round(
                (cameraY - baseY) / tileHeight
            ) * tileHeight;

        Vector3 originalPosition =
            rootRenderer.transform.position;

        originalPosition.y = centerY;

        rootRenderer.transform.position =
            originalPosition;

        for (int i = 0; i < rootCopies.Count; i++)
        {
            SpriteRenderer copy = rootCopies[i];

            bool needed = i < requiredCopies;

            copy.gameObject.SetActive(needed);

            if (!needed)
                continue;

            int distance = i / 2 + 1;

            int direction =
                i % 2 == 0 ? 1 : -1;

            Vector3 copyPosition =
                rootRenderer.transform.position;

            copyPosition.y +=
                distance * direction * tileHeight;

            copy.transform.position = copyPosition;

            copy.transform.localScale =
                rootRenderer.transform.localScale;

            copy.sprite = rootRenderer.sprite;
        }
    }

    private void CreateRootCopy()
    {
        GameObject copyObject = new GameObject(
            "RootCopy_" + rootCopies.Count
        );

        copyObject.transform.SetParent(
            rootRenderer.transform.parent,
            false
        );

        copyObject.transform.localPosition =
            rootRenderer.transform.localPosition;

        copyObject.transform.localRotation =
            rootRenderer.transform.localRotation;

        copyObject.transform.localScale =
            rootRenderer.transform.localScale;

        SpriteRenderer copy =
            copyObject.AddComponent<SpriteRenderer>();

        copy.sprite = rootRenderer.sprite;
        copy.sharedMaterial =
            rootRenderer.sharedMaterial;

        copy.color = rootRenderer.color;

        copy.sortingLayerID =
            rootRenderer.sortingLayerID;

        copy.sortingOrder =
            rootRenderer.sortingOrder;

        copy.flipX = rootRenderer.flipX;
        copy.flipY = rootRenderer.flipY;

        rootCopies.Add(copy);
    }

    private void AnimateRoots()
    {
        if (rootRenderer == null ||
            rootFrames == null ||
            rootFrames.Length < 2)
            return;

        animationTimer += Time.deltaTime;

        float duration =
            Mathf.Max(0.01f, frameDuration);

        while (animationTimer >= duration)
        {
            animationTimer -= duration;

            currentFrame += animationDirection;

            if (currentFrame >= rootFrames.Length - 1)
            {
                currentFrame = rootFrames.Length - 1;
                animationDirection = -1;
            }
            else if (currentFrame <= 0)
            {
                currentFrame = 0;
                animationDirection = 1;
            }

            ApplyCurrentFrame();
        }
    }

    private void ApplyCurrentFrame()
    {
        if (rootRenderer == null ||
            rootFrames == null ||
            rootFrames.Length == 0)
            return;

        Sprite frame = rootFrames[currentFrame];

        rootRenderer.sprite = frame;

        foreach (SpriteRenderer copy in rootCopies)
        {
            if (copy != null)
                copy.sprite = frame;
        }
    }

    private void ResetAnimation()
    {
        currentFrame = 0;
        animationDirection = 1;
        animationTimer = 0f;

        ApplyCurrentFrame();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryKill(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryKill(other);
    }

    private void TryKill(Collider2D other)
    {
        if (!isActive ||
            cameraFollow == null ||
            !cameraFollow.IsChasing ||
            cameraFollow.IsChaseGracePeriod ||
            Time.timeScale == 0f)
            return;

        PlayerHealth health =
            other.GetComponentInParent<PlayerHealth>();

        if (health != null && !health.IsDead)
        {
            health.Kill();
        }
    }

    private void SetCorruptionActive(bool active)
    {
        if (isActive != active)
        {
            ResetAnimation();
        }

        isActive = active;

        if (killCollider != null)
            killCollider.enabled = active;

        if (corruptionVisual != null)
            corruptionVisual.SetActive(active);

        if (!active)
        {
            foreach (SpriteRenderer copy in rootCopies)
            {
                if (copy != null)
                    copy.gameObject.SetActive(false);
            }
        }
    }
}