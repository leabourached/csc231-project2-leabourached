using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private Transform target;

    [Header("Camera Position")]
    [SerializeField] private float verticalOffset = 1f;
    [SerializeField] private float lookAheadDistance = 1.5f;

    [Header("Camera Smoothness")]
    [SerializeField] private float horizontalSmoothTime = 0.15f;
    [SerializeField] private float verticalSmoothTime = 0.25f;
    [SerializeField] private float lookAheadSmoothTime = 0.3f;

    [Header("Camera Restrictions")]
    [SerializeField] private BoxCollider2D levelBounds;

    [Header("Chase Settings")]
    [SerializeField] private BoxCollider2D chaseBounds;
    [SerializeField] private BoxCollider2D chaseStartArea;
    [SerializeField] private float chaseSpeed = 3.5f;
    [SerializeField] private float chaseCameraSize = 7f;
    [SerializeField] private float respawnGracePeriod = 2f;

    [Header("Chase Camera Shake")]
    [SerializeField] private bool enableChaseShake = true;
    [SerializeField] private float shakeIntensity = 0.12f;
    [SerializeField] private float shakeFrequency = 18f;
    [SerializeField] private float shakeFadeSpeed = 5f;

    [Header("Boss Arena Settings")]
    [SerializeField] private BoxCollider2D bossBounds;
    [SerializeField] private BoxCollider2D bossEntryArea;
    [SerializeField] private float bossVerticalOffset = 1f;
    [SerializeField] private float bossCameraSize = 6f;

    [Header("Zoom Settings")]
    [SerializeField] private float zoomSmoothTime = 0.8f;

    private enum CameraMode
    {
        Normal,
        Chase,
        Boss
    }

    private CameraMode currentMode = CameraMode.Normal;

    private Camera cam;
    private Rigidbody2D targetBody;
    private BoxCollider2D activeBounds;

    private float horizontalVelocity;
    private float verticalVelocity;
    private float lookAheadVelocity;
    private float zoomVelocity;

    private float currentLookAhead;
    private float facingDirection = 1f;
    private float cameraZ;
    private float normalCameraSize;
    private float chaseX;
    private float graceTimer;

    private float shakeTimer;
    private float currentShakeIntensity;

    private Vector3 baseCameraPosition;

    private static bool chaseHasStarted;
    private static string chaseScene;

    public bool IsChasing =>
        currentMode == CameraMode.Chase;

    public bool IsChaseGracePeriod =>
        IsChasing && graceTimer > 0f;

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay()
    {
        ResetProgress();
    }

    public static void ResetProgress()
    {
        chaseHasStarted = false;
        chaseScene = null;
    }

    void Start()
    {
        if (target == null)
        {
            Debug.LogError("CameraFollow: Assign Fern as Target!");
            enabled = false;
            return;
        }

        cam = GetComponent<Camera>();
        targetBody = target.GetComponent<Rigidbody2D>();

        cameraZ = transform.position.z;
        normalCameraSize = cam.orthographicSize;

        activeBounds = levelBounds;
        currentLookAhead = lookAheadDistance;

        bool resumeChase =
            chaseHasStarted &&
            chaseScene == gameObject.scene.path &&
            chaseStartArea != null &&
            ShrineCheckpoint.UnlockedCount > 0 &&
            target.position.x >= chaseStartArea.bounds.min.x;

        if (resumeChase)
        {
            ResetChasePosition();

            Debug.Log("Chase resumed from checkpoint!");
        }
        else
        {
            Vector3 startPosition = new Vector3(
                target.position.x + currentLookAhead,
                target.position.y + verticalOffset,
                cameraZ
            );

            transform.position =
                RestrictPosition(startPosition);

            baseCameraPosition = transform.position;
        }
    }

    public void ResetChasePosition()
    {
        if (target == null || cam == null)
            return;

        currentMode = CameraMode.Chase;

        chaseHasStarted = true;
        chaseScene = gameObject.scene.path;

        activeBounds = chaseBounds != null
            ? chaseBounds
            : levelBounds;

        graceTimer = respawnGracePeriod;

        horizontalVelocity = 0f;
        verticalVelocity = 0f;
        lookAheadVelocity = 0f;
        zoomVelocity = 0f;

        currentShakeIntensity = 0f;
        shakeTimer = 0f;

        facingDirection = 1f;
        currentLookAhead = lookAheadDistance;

        cam.orthographicSize =
            Mathf.Max(0.1f, chaseCameraSize);

        Vector3 newPosition = new Vector3(
            target.position.x + currentLookAhead,
            target.position.y + verticalOffset,
            cameraZ
        );

        baseCameraPosition =
            RestrictPosition(newPosition);

        transform.position = baseCameraPosition;

        chaseX = baseCameraPosition.x;

        Debug.Log("Chase position reset!");
    }

    void LateUpdate()
    {
        if (target == null || Time.timeScale == 0f)
            return;

        CheckCameraAreas();

        if (targetBody != null)
        {
            float movement = targetBody.linearVelocity.x;

            if (Mathf.Abs(movement) > 0.1f)
                facingDirection = Mathf.Sign(movement);
        }

        float desiredLookAhead =
            currentMode == CameraMode.Boss
            ? 0f
            : facingDirection * lookAheadDistance;

        currentLookAhead = Mathf.SmoothDamp(
            currentLookAhead,
            desiredLookAhead,
            ref lookAheadVelocity,
            lookAheadSmoothTime
        );

        float desiredSize = normalCameraSize;

        if (currentMode == CameraMode.Chase)
            desiredSize = chaseCameraSize;
        else if (currentMode == CameraMode.Boss)
            desiredSize = bossCameraSize;

        cam.orthographicSize = Mathf.SmoothDamp(
            cam.orthographicSize,
            Mathf.Max(0.1f, desiredSize),
            ref zoomVelocity,
            zoomSmoothTime
        );

        float desiredX;
        float desiredY;

        if (currentMode == CameraMode.Chase)
        {
            if (graceTimer > 0f)
            {
                graceTimer -= Time.deltaTime;
            }
            else
            {
                chaseX += chaseSpeed * Time.deltaTime;
            }

            desiredX = chaseX;
            desiredY = target.position.y + verticalOffset;
        }
        else if (currentMode == CameraMode.Boss)
        {
            desiredX = target.position.x;
            desiredY = target.position.y + bossVerticalOffset;
        }
        else
        {
            desiredX = target.position.x + currentLookAhead;
            desiredY = target.position.y + verticalOffset;
        }

        Vector3 desiredPosition = new Vector3(
            desiredX,
            desiredY,
            cameraZ
        );

        desiredPosition = RestrictPosition(desiredPosition);

        float smoothX;

        if (currentMode == CameraMode.Chase)
        {
            smoothX = desiredPosition.x;
        }
        else
        {
            smoothX = Mathf.SmoothDamp(
                baseCameraPosition.x,
                desiredPosition.x,
                ref horizontalVelocity,
                horizontalSmoothTime
            );
        }

        float smoothY = Mathf.SmoothDamp(
            baseCameraPosition.y,
            desiredPosition.y,
            ref verticalVelocity,
            verticalSmoothTime
        );

        Vector3 smoothPosition = new Vector3(
            smoothX,
            smoothY,
            cameraZ
        );

        Vector3 restrictedPosition =
            RestrictPosition(smoothPosition);

        if (restrictedPosition.x != smoothPosition.x)
            horizontalVelocity = 0f;

        if (restrictedPosition.y != smoothPosition.y)
            verticalVelocity = 0f;

        baseCameraPosition = restrictedPosition;

        ApplyChaseShake();
    }

    private void ApplyChaseShake()
    {
        bool shouldShake =
            enableChaseShake &&
            IsChasing &&
            !IsChaseGracePeriod;

        float desiredIntensity = shouldShake
            ? Mathf.Max(0f, shakeIntensity)
            : 0f;

        currentShakeIntensity = Mathf.MoveTowards(
            currentShakeIntensity,
            desiredIntensity,
            Mathf.Max(0.01f, shakeFadeSpeed) *
            Time.deltaTime
        );

        if (currentShakeIntensity <= 0.001f)
        {
            transform.position = baseCameraPosition;
            return;
        }

        shakeTimer += Time.deltaTime * shakeFrequency;

        float shakeX =
            (Mathf.PerlinNoise(shakeTimer, 0.5f) - 0.5f)
            * 2f * currentShakeIntensity;

        float shakeY =
            (Mathf.PerlinNoise(0.5f, shakeTimer) - 0.5f)
            * 2f * currentShakeIntensity;

        Vector3 shakeOffset = new Vector3(
            shakeX * 0.6f,
            shakeY,
            0f
        );

        transform.position = RestrictPosition(
            baseCameraPosition + shakeOffset
        );
    }

    private void CheckCameraAreas()
    {
        Vector2 playerPosition = target.position;

        if (currentMode != CameraMode.Boss &&
            bossEntryArea != null &&
            bossEntryArea.OverlapPoint(playerPosition))
        {
            if (chaseStartArea == null ||
                ShrineCheckpoint.UnlockedCount >= 4)
            {
                EnterBossArena();
                return;
            }
        }

        if (currentMode == CameraMode.Normal &&
            chaseStartArea != null &&
            chaseStartArea.OverlapPoint(playerPosition))
        {
            StartChase();
        }
    }

    public void StartChase()
    {
        if (currentMode != CameraMode.Normal)
            return;

        currentMode = CameraMode.Chase;

        chaseHasStarted = true;
        chaseScene = gameObject.scene.path;

        activeBounds = chaseBounds != null
            ? chaseBounds
            : levelBounds;

        chaseX = baseCameraPosition.x;
        graceTimer = 0f;

        horizontalVelocity = 0f;
        verticalVelocity = 0f;
        zoomVelocity = 0f;

        Debug.Log("Corruption chase started!");
    }

    public void EnterBossArena()
    {
        if (currentMode == CameraMode.Boss)
            return;

        currentMode = CameraMode.Boss;
        activeBounds = bossBounds;

        graceTimer = 0f;

        horizontalVelocity = 0f;
        verticalVelocity = 0f;
        lookAheadVelocity = 0f;
        zoomVelocity = 0f;

        Debug.Log("Boss arena camera activated!");
    }

    public void ReturnToNormal()
    {
        currentMode = CameraMode.Normal;
        activeBounds = levelBounds;

        graceTimer = 0f;

        horizontalVelocity = 0f;
        verticalVelocity = 0f;
        zoomVelocity = 0f;
    }

    private Vector3 RestrictPosition(Vector3 position)
    {
        if (activeBounds == null || cam == null)
            return position;

        Transform boundsTransform = activeBounds.transform;

        Vector3 center = boundsTransform.TransformPoint(
            activeBounds.offset
        );

        Vector3 scale = boundsTransform.lossyScale;

        float boundsHalfWidth =
            activeBounds.size.x * Mathf.Abs(scale.x) / 2f;

        float boundsHalfHeight =
            activeBounds.size.y * Mathf.Abs(scale.y) / 2f;

        float cameraHalfHeight = cam.orthographicSize;

        float cameraHalfWidth =
            cameraHalfHeight * cam.aspect;

        float minX = center.x - boundsHalfWidth
                     + cameraHalfWidth;

        float maxX = center.x + boundsHalfWidth
                     - cameraHalfWidth;

        float minY = center.y - boundsHalfHeight
                     + cameraHalfHeight;

        float maxY = center.y + boundsHalfHeight
                     - cameraHalfHeight;

        position.x = minX <= maxX
            ? Mathf.Clamp(position.x, minX, maxX)
            : center.x;

        position.y = minY <= maxY
            ? Mathf.Clamp(position.y, minY, maxY)
            : center.y;

        position.z = cameraZ;

        return position;
    }
}