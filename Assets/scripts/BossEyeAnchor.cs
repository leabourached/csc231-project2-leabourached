using UnityEngine;

[DefaultExecutionOrder(10000)]
public class BossEyeAnchor : MonoBehaviour
{
    public Camera gameCamera;

    [Header("Eye Screen Position")]
    [Range(0f, 1f)]
    public float horizontalPosition = 0.5f;

    [Range(0f, 1f)]
    public float verticalPosition = 0.85f;

    private bool anchored;
    private float originalZ;

    public void Activate()
    {
        if (anchored)
            return;

        if (gameCamera == null)
            gameCamera = Camera.main;

        if (gameCamera == null)
            return;

        originalZ = transform.position.z;

        // Stop the background from moving the eye.
        transform.SetParent(null, true);

        anchored = true;

        PositionEye();
    }

    void LateUpdate()
    {
        if (anchored)
            PositionEye();
    }

    private void PositionEye()
    {
        if (gameCamera == null)
            return;

        float depth =
            originalZ - gameCamera.transform.position.z;

        Vector3 position =
            gameCamera.ViewportToWorldPoint(
                new Vector3(
                    horizontalPosition,
                    verticalPosition,
                    depth
                )
            );

        position.z = originalZ;

        transform.position = position;
    }
}