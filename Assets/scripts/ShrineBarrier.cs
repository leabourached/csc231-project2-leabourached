using UnityEngine;
using System.Collections.Generic;

[DefaultExecutionOrder(-50)]
[RequireComponent(typeof(BoxCollider2D))]
public class ShrineBarrier : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CameraFollow cameraFollow;
    [SerializeField] private PlayerHealth player;
    [SerializeField] private GameObject barrierVisual;

    [Header("Shrine Requirement")]
    [SerializeField] private int requiredShrines = 4;

    [Header("Barrier Detection")]
    [SerializeField] private float detectionOffset = 0f;

    [Header("Root Animation")]
    [SerializeField] private SpriteRenderer rootRenderer;
    [SerializeField] private Sprite[] rootFrames;
    [SerializeField] private float frameDuration = 0.15f;

    [Header("Vertical Repetition")]
    [Range(0f, 0.4f)]
    [SerializeField] private float verticalOverlap = 0.08f;

    [SerializeField] private int extraCopies = 1;

    private BoxCollider2D barrierCollider;
    private Camera gameCamera;

    private bool unlocked;
    private float nextTeleportTime;

    private int currentFrame;
    private int direction = 1;
    private float animationTimer;

    private float originalVisualY;
    private float tileHeight;

    private readonly List<SpriteRenderer> rootCopies =
        new List<SpriteRenderer>();

    private void Awake()
    {
        barrierCollider = GetComponent<BoxCollider2D>();
        barrierCollider.isTrigger = true;

        if (rootRenderer == null && barrierVisual != null)
        {
            rootRenderer =
                barrierVisual.GetComponent<SpriteRenderer>();
        }

        if (rootRenderer != null)
        {
            originalVisualY =
                rootRenderer.transform.position.y;

            if (rootFrames != null &&
                rootFrames.Length > 0)
            {
                rootRenderer.sprite = rootFrames[0];
            }
        }
    }

    private void Start()
    {
        if (cameraFollow == null)
        {
            cameraFollow =
                FindFirstObjectByType<CameraFollow>();
        }

        if (player == null)
        {
            player =
                FindFirstObjectByType<PlayerHealth>();
        }

        if (cameraFollow != null)
        {
            gameCamera =
                cameraFollow.GetComponent<Camera>();
        }

        if (gameCamera == null)
            gameCamera = Camera.main;

        CheckShrines();
    }

    private void Update()
    {
        if (unlocked)
            return;

        CheckShrines();

        if (unlocked)
            return;

        AnimateRoots();
        CheckPlayerPosition();
    }

    private void LateUpdate()
    {
        if (unlocked)
            return;

        UpdateVerticalCopies();
    }

    private void CheckShrines()
    {
        if (ShrineCheckpoint.UnlockedCount >= requiredShrines)
        {
            UnlockBarrier();
        }
    }

    private void UnlockBarrier()
    {
        if (unlocked)
            return;

        unlocked = true;
        barrierCollider.enabled = false;

        if (barrierVisual != null)
            barrierVisual.SetActive(false);

        if (rootRenderer != null)
            rootRenderer.enabled = false;

        foreach (SpriteRenderer copy in rootCopies)
        {
            if (copy != null)
                copy.gameObject.SetActive(false);
        }

        Debug.Log("All shrines restored! Barrier unlocked.");
    }

    private void CheckPlayerPosition()
    {
        if (player == null ||
            player.IsDead ||
            Time.timeScale == 0f)
            return;

        if (cameraFollow == null ||
            !cameraFollow.IsChasing)
            return;

        float barrierEdge =
            barrierCollider.bounds.min.x +
            detectionOffset;

        if (player.transform.position.x >= barrierEdge)
        {
            TryReturnPlayer(player);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        DetectPlayer(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        DetectPlayer(other);
    }

    private void DetectPlayer(Collider2D other)
    {
        PlayerHealth health =
            other.GetComponentInParent<PlayerHealth>();

        if (health != null)
            TryReturnPlayer(health);
    }

    private void TryReturnPlayer(PlayerHealth health)
    {
        CheckShrines();

        if (unlocked ||
            health == null ||
            health.IsDead ||
            Time.timeScale == 0f ||
            Time.time < nextTeleportTime)
            return;

        if (cameraFollow == null)
        {
            Debug.LogError("Barrier: CameraFollow missing!");
            return;
        }

        Vector3 destination;
        string destinationName;

        // Fern already has three Pyrkas.
        // Send him to a locked shrine instead.
        if (Pyrka.HasAllPyrkas)
        {
            ShrineCheckpoint shrine =
                FindEarliestLockedShrine();

            if (shrine == null)
            {
                Debug.LogError(
                    "Barrier: No locked shrine found!"
                );

                return;
            }

            destination = shrine.ReturnPosition;
            destinationName = shrine.name;

            Debug.Log(
                "Fern has 3 Pyrkas. Returning to locked shrine."
            );
        }
        else
        {
            Pyrka missingPyrka =
                FindEarliestMissingPyrka();

            if (missingPyrka == null)
            {
                Debug.LogError(
                    "Barrier: No missing Pyrka found. " +
                    "Check Pyrka IDs and shrine progress."
                );

                return;
            }

            Transform returnPoint =
                missingPyrka.transform.Find("ReturnPoint");

            if (returnPoint == null)
            {
                Debug.LogError(
                    "Missing ReturnPoint on " +
                    missingPyrka.name
                );

                return;
            }

            destination = returnPoint.position;
            destinationName = missingPyrka.name;
        }

        TeleportPlayer(
            health,
            destination,
            destinationName
        );
    }

    private Pyrka FindEarliestMissingPyrka()
    {
        Pyrka[] allPyrkas =
            FindObjectsByType<Pyrka>(
                FindObjectsSortMode.None
            );

        Pyrka earliest = null;

        foreach (Pyrka pyrka in allPyrkas)
        {
            if (pyrka.IsCollected)
                continue;

            if (pyrka.gameObject.scene != gameObject.scene)
                continue;

            if (earliest == null ||
                pyrka.transform.position.x <
                earliest.transform.position.x)
            {
                earliest = pyrka;
            }
        }

        return earliest;
    }

    private ShrineCheckpoint FindEarliestLockedShrine()
    {
        ShrineCheckpoint[] allShrines =
            FindObjectsByType<ShrineCheckpoint>(
                FindObjectsSortMode.None
            );

        ShrineCheckpoint earliest = null;

        foreach (ShrineCheckpoint shrine in allShrines)
        {
            if (shrine.IsUnlocked)
                continue;

            if (shrine.gameObject.scene != gameObject.scene)
                continue;

            if (earliest == null ||
                shrine.transform.position.x <
                earliest.transform.position.x)
            {
                earliest = shrine;
            }
        }

        return earliest;
    }

    private void TeleportPlayer(
        PlayerHealth health,
        Vector3 destination,
        string destinationName)
    {
        nextTeleportTime = Time.time + 1f;

        destination.z = health.transform.position.z;

        PlayerController controller =
            health.GetComponent<PlayerController>();

        if (controller != null)
            controller.CancelAttack();

        Rigidbody2D body =
            health.GetComponent<Rigidbody2D>();

        health.transform.position = destination;

        if (body != null)
        {
            body.position = destination;
            body.linearVelocity = Vector2.zero;
            body.angularVelocity = 0f;
        }

        Physics2D.SyncTransforms();

        cameraFollow.ResetChasePosition();

        Debug.Log(
            "Barrier returned Fern to: " +
            destinationName
        );
    }

    private void UpdateVerticalCopies()
    {
        if (rootRenderer == null ||
            rootRenderer.sprite == null ||
            gameCamera == null)
            return;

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
            gameCamera.orthographicSize * 2f;

        int copiesEachSide =
            Mathf.CeilToInt(
                cameraHeight / (2f * tileHeight)
            ) + Mathf.Max(1, extraCopies);

        int requiredCopies = copiesEachSide * 2;

        while (rootCopies.Count < requiredCopies)
        {
            CreateRootCopy();
        }

        float cameraY =
            gameCamera.transform.position.y;

        float centerY =
            originalVisualY +
            Mathf.Round(
                (cameraY - originalVisualY) / tileHeight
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

            int verticalDirection =
                i % 2 == 0 ? 1 : -1;

            Vector3 copyPosition =
                rootRenderer.transform.position;

            copyPosition.y +=
                distance *
                verticalDirection *
                tileHeight;

            copy.transform.position = copyPosition;

            copy.transform.localScale =
                rootRenderer.transform.localScale;

            copy.sprite = rootRenderer.sprite;
        }
    }

    private void CreateRootCopy()
    {
        GameObject copyObject = new GameObject(
            "BarrierRootCopy_" + rootCopies.Count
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
        copy.sharedMaterial = rootRenderer.sharedMaterial;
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

            currentFrame += direction;

            if (currentFrame >= rootFrames.Length - 1)
            {
                currentFrame = rootFrames.Length - 1;
                direction = -1;
            }
            else if (currentFrame <= 0)
            {
                currentFrame = 0;
                direction = 1;
            }

            ApplyCurrentFrame();
        }
    }

    private void ApplyCurrentFrame()
    {
        Sprite frame = rootFrames[currentFrame];

        rootRenderer.sprite = frame;

        foreach (SpriteRenderer copy in rootCopies)
        {
            if (copy != null)
                copy.sprite = frame;
        }
    }
}