using UnityEngine;
using System.Collections;

public class GroundCorruption : MonoBehaviour
{
    public SpriteRenderer visual;
    public Sprite[] frames;

    public float frameDuration = 0.2f;
    public float groundOffset = 0f;

    public static GroundCorruption Active
    { get; private set; }

    public static float SpeedMultiplier =>
        Active != null && Active.slowed ? 0.5f : 1f;

    private Collider2D zone;
    private PlayerHealth player;

    private bool slowed;
    private bool growing;

    private Coroutine routine;

    void Awake()
    {
        zone = GetComponent<Collider2D>();

        if (visual == null)
            visual = GetComponentInChildren<SpriteRenderer>();

        Clear();
    }

    public void Grow()
    {
        Clear();

        if (player == null)
            player = FindFirstObjectByType<PlayerHealth>();

        if (player == null || player.IsDead)
            return;

        if (visual == null || zone == null)
            return;

        // Keep the original horizontal orientation.
        transform.rotation = Quaternion.identity;

        if (visual.transform != transform)
            visual.transform.localRotation =
                Quaternion.identity;

        MoveUnderFern();

        Active = this;
        growing = true;

        visual.color = Color.white;
        visual.sortingOrder = 20;

        visual.enabled = true;
        zone.enabled = true;

        Physics2D.SyncTransforms();

        routine = StartCoroutine(Animate());
    }

    private void MoveUnderFern()
    {
        Vector3 position = transform.position;

        position.x = player.transform.position.x;

        RaycastHit2D[] hits = Physics2D.RaycastAll(
            player.transform.position,
            Vector2.down,
            30f
        );

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider != null &&
                !hit.collider.isTrigger &&
                hit.collider.CompareTag("Ground"))
            {
                position.y = hit.point.y + groundOffset;
                break;
            }
        }

        transform.position = position;
    }

    private IEnumerator Animate()
    {
        if (frames == null || frames.Length == 0)
            yield break;

        foreach (Sprite frame in frames)
        {
            visual.sprite = frame;

            yield return new WaitForSeconds(
                frameDuration
            );
        }

        routine = null;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!growing)
            return;

        PlayerHealth health =
            other.GetComponentInParent<PlayerHealth>();

        if (health != null && !health.IsDead)
            slowed = true;
    }

    public void Clear()
    {
        if (routine != null)
        {
            StopCoroutine(routine);
            routine = null;
        }

        growing = false;
        slowed = false;

        if (zone != null)
            zone.enabled = false;

        if (visual != null)
            visual.enabled = false;

        if (Active == this)
            Active = null;
    }

    private void OnDisable()
    {
        Clear();
    }
}