using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class BossProjectile : MonoBehaviour
{
    public Sprite[] frames;

    public float speed = 6f;
    public float frameDuration = 0.12f;
    public float lifetime = 5f;
    public float hitRadius = 0.25f;

    [Header("Lantern Swing Defense")]
    public float destructionRadius = 2.5f;

    private Vector2 direction;

    private Rigidbody2D body;
    private SpriteRenderer visual;

    private PlayerHealth player;
    private PlayerController controller;
    private Animator playerAnimator;

    private float age;
    private bool spent;
    private bool launched;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        visual = GetComponent<SpriteRenderer>();

        body.bodyType = RigidbodyType2D.Kinematic;
        body.gravityScale = 0f;
        body.simulated = true;

        player = FindFirstObjectByType<PlayerHealth>();

        if (player != null)
        {
            controller =
                player.GetComponent<PlayerController>();

            playerAnimator =
                player.GetComponent<Animator>();
        }
    }

    public void Launch(Vector2 target)
    {
        direction = (target - body.position).normalized;

        float angle = Mathf.Atan2(
            -direction.y,
            -direction.x
        ) * Mathf.Rad2Deg;

        transform.rotation =
            Quaternion.Euler(0, 0, angle);

        launched = true;
    }

    private bool FernIsSwinging()
    {
        if (player == null ||
            player.IsDead ||
            controller == null ||
            !controller.isActiveAndEnabled ||
            playerAnimator == null ||
            Time.timeScale == 0f)
            return false;

        AnimatorStateInfo state =
            playerAnimator.GetCurrentAnimatorStateInfo(0);

        if (state.IsName("Base Layer.fern_attack") &&
            state.normalizedTime < 1f)
            return true;

        if (playerAnimator.IsInTransition(0))
        {
            AnimatorStateInfo next =
                playerAnimator.GetNextAnimatorStateInfo(0);

            if (next.IsName("Base Layer.fern_attack"))
                return true;
        }

        return Mouse.current != null &&
               Mouse.current.leftButton.wasPressedThisFrame;
    }

    private bool CheckSwingDefense(Vector2 position)
    {
        if (!FernIsSwinging())
            return false;

        float distance = Vector2.Distance(
            position,
            player.transform.position
        );

        if (distance <= destructionRadius)
        {
            DestroyByAttack();
            return true;
        }

        return false;
    }

    void FixedUpdate()
    {
        if (spent || !launched)
            return;

        float distance = speed * Time.fixedDeltaTime;

        Vector2 nextPosition =
            body.position + direction * distance;

        if (CheckSwingDefense(body.position) ||
            CheckSwingDefense(nextPosition))
            return;

        RaycastHit2D[] hits = Physics2D.CircleCastAll(
            body.position,
            hitRadius,
            direction,
            distance
        );

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider == null)
                continue;

            PlayerHealth health =
                hit.collider.GetComponentInParent<PlayerHealth>();

            if (health != null && !health.IsDead)
            {
                HitPlayer(health);
                return;
            }
        }

        body.MovePosition(nextPosition);
    }

    void Update()
    {
        if (spent || !launched)
            return;

        if (CheckSwingDefense(transform.position))
            return;

        age += Time.deltaTime;

        if (frames != null && frames.Length > 0)
        {
            int index = Mathf.Min(
                Mathf.FloorToInt(
                    age / Mathf.Max(0.01f, frameDuration)
                ),
                frames.Length - 1
            );

            visual.sprite = frames[index];
        }

        if (age >= lifetime)
            RemoveProjectile();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (spent || !launched)
            return;

        if (CheckSwingDefense(transform.position))
            return;

        PlayerHealth health =
            other.GetComponentInParent<PlayerHealth>();

        if (health != null && !health.IsDead)
        {
            HitPlayer(health);
        }
        else if (!other.isTrigger &&
                 other.CompareTag("Ground"))
        {
            RemoveProjectile();
        }
    }

    public void DestroyByAttack()
    {
        if (spent || !launched)
            return;

        Debug.Log("Fern destroyed a boss projectile!");

        RemoveProjectile();
    }

    private void HitPlayer(PlayerHealth health)
    {
        if (spent)
            return;

        if (CheckSwingDefense(transform.position))
            return;

        Debug.Log("Boss projectile hit Fern!");

        RemoveProjectile();

        health.TakeDamage(1);
    }

    private void RemoveProjectile()
    {
        if (spent)
            return;

        spent = true;

        body.simulated = false;
        visual.enabled = false;

        Destroy(gameObject);
    }
}