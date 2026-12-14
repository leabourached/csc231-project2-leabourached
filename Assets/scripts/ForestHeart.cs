using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using System.Collections.Generic;

public class ForestHeart : MonoBehaviour
{
    [Header("Temporary Testing")]
    public bool testWithoutShrines = false;

    [Header("Heart Visual")]
    public SpriteRenderer heartRenderer;

    [Header("Animations")]
    public Sprite[] idleFrames;
    public Sprite[] purificationFrames;

    public float frameDuration = 0.2f;
    public float heartbeatPause = 0.5f;

    [Header("Boss References")]
    public AncientEye eye;
    public GroundCorruption corruption;
    public BossProjectile projectilePrefab;
    public Transform projectileOrigin;
    public PlayerHealth player;

    [Header("Combat")]
    public int maxHP = 12;
    public float restDuration = 6f;

    [Header("Projectile Bombardment")]
    public float spawnWidth = 14f;
    public float spawnHeightVariation = 1.5f;
    public float phaseOneDuration = 9f;

    [Header("Boss Events")]
    public UnityEvent onVictory;

    public int CurrentHP { get; private set; }
    public bool Vulnerable { get; private set; }

    private bool started;
    private bool animating = true;

    private int currentFrame;
    private float timer;

    private readonly List<BossProjectile> shots =
        new List<BossProjectile>();

    void Start()
    {
        CurrentHP = maxHP;

        if (heartRenderer == null)
        {
            heartRenderer =
                GetComponentInChildren<SpriteRenderer>();
        }

        if (idleFrames.Length > 0 &&
            heartRenderer != null)
        {
            heartRenderer.sprite = idleFrames[0];
        }
    }

    void Update()
    {
        if (!animating ||
            idleFrames.Length == 0 ||
            heartRenderer == null)
            return;

        timer += Time.deltaTime;

        float duration = frameDuration +
            (currentFrame == 0 ? heartbeatPause : 0f);

        if (timer >= duration)
        {
            timer = 0f;

            currentFrame =
                (currentFrame + 1) % idleFrames.Length;

            heartRenderer.sprite =
                idleFrames[currentFrame];
        }
    }

    public void Begin(PlayerHealth health)
    {
        if (started ||
            health == null ||
            health.IsDead)
            return;

        bool bypassShrines = false;

#if UNITY_EDITOR
        bypassShrines = testWithoutShrines;
#endif

        if (!bypassShrines &&
            ShrineCheckpoint.UnlockedCount < 4)
            return;

        if (eye == null ||
            corruption == null ||
            projectilePrefab == null ||
            projectileOrigin == null ||
            heartRenderer == null)
        {
            Debug.LogError(
                "ForestHeart: Missing boss references!"
            );

            return;
        }

        player = health;
        started = true;

        StartCoroutine(Fight());
    }

    public void TakeDamage(int damage)
    {
        if (!Vulnerable ||
            CurrentHP <= 0 ||
            player == null ||
            player.IsDead ||
            damage <= 0)
            return;

        CurrentHP = Mathf.Max(
            0, CurrentHP - damage
        );

        if (CurrentHP == 0)
            Vulnerable = false;
    }

    private IEnumerator Fight()
    {
        CurrentHP = maxHP;

        while (CurrentHP > 0 && !player.IsDead)
        {
            Vulnerable = false;

            eye.OpenEye();

            yield return new WaitForSeconds(1.2f);

            if (player.IsDead)
                break;

            yield return StartCoroutine(
                Bombardment()
            );

            ClearAttacks();

            if (player.IsDead)
                break;

            eye.CloseEye();

            yield return new WaitForSeconds(1.5f);

            if (player.IsDead)
                break;

            Vulnerable = true;

            float elapsed = 0f;

            while (elapsed < restDuration &&
                   CurrentHP > 0 &&
                   !player.IsDead)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            Vulnerable = false;
        }

        ClearAttacks();
        Vulnerable = false;

        if (player.IsDead)
            yield break;

        // Final purification.
        // The boss does not regenerate.

        eye.CloseEye();
        animating = false;

        foreach (Sprite frame in purificationFrames)
        {
            heartRenderer.sprite = frame;

            yield return new WaitForSeconds(
                frameDuration
            );
        }

        onVictory?.Invoke();
    }

    private IEnumerator Bombardment()
    {
        float duration = phaseOneDuration;
        float corruptionInterval = 4f;

        float elapsed = 0f;
        float nextShot = 0.5f;
        float nextCorruption = corruptionInterval;

        corruption.Grow();

        while (elapsed < duration &&
               !player.IsDead)
        {
            elapsed += Time.deltaTime;

            if (elapsed >= nextCorruption)
            {
                if (GroundCorruption.Active == null)
                    corruption.Grow();

                nextCorruption =
                    elapsed + corruptionInterval;
            }

            if (elapsed >= nextShot)
            {
                FireProjectile();

                nextShot = elapsed +
                    Random.Range(1.5f, 2f);
            }

            yield return null;
        }

        float remaining = 1.5f;

        while (remaining > 0f && !player.IsDead)
        {
            remaining -= Time.deltaTime;
            yield return null;
        }
    }

    private void FireProjectile()
    {
        if (projectilePrefab == null ||
            player == null ||
            player.IsDead)
            return;

        Vector3 spawn = projectileOrigin.position;

        spawn.x += Random.Range(
            -spawnWidth / 2f,
             spawnWidth / 2f
        );

        spawn.y += Random.Range(
            0f, spawnHeightVariation
        );

        Vector2 target = player.transform.position;

        if (Random.value < 0.45f)
        {
            target.x += Random.Range(-3.5f, 3.5f);
        }

        BossProjectile shot = Instantiate(
            projectilePrefab,
            spawn,
            Quaternion.identity
        );

        shot.speed = Random.Range(7f, 11f);

        shot.Launch(target);

        shots.Add(shot);

        shots.RemoveAll(item => item == null);
    }

    private void ClearAttacks()
    {
        if (corruption != null)
            corruption.Clear();

        foreach (BossProjectile shot in shots)
        {
            if (shot != null)
                Destroy(shot.gameObject);
        }

        shots.Clear();
    }
}