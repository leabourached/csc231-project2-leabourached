using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class MagicalElevator : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float travelHeight = 5f;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float startDelay = 1.5f;
    [SerializeField] private float waitAtTop = 3f;

    private Rigidbody2D body;
    private Vector2 bottomPosition;
    private Vector2 topPosition;

    public bool IsMoving { get; private set; }

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();

        bottomPosition = body.position;
        topPosition = bottomPosition +
            Vector2.up * travelHeight;
    }

    public void ActivateElevator()
    {
        if (IsMoving)
            return;

        IsMoving = true;

        StartCoroutine(ElevatorSequence());
    }

    private IEnumerator ElevatorSequence()
    {
        yield return new WaitForSeconds(startDelay);

        yield return StartCoroutine(
            MoveToPosition(topPosition)
        );

        yield return new WaitForSeconds(waitAtTop);

        yield return StartCoroutine(
            MoveToPosition(bottomPosition)
        );

        IsMoving = false;
    }

    private IEnumerator MoveToPosition(Vector2 target)
    {
        while (Vector2.Distance(body.position, target) > 0.001f)
        {
            yield return new WaitForFixedUpdate();

            Vector2 nextPosition = Vector2.MoveTowards(
                body.position,
                target,
                Mathf.Max(0.01f, moveSpeed) *
                Time.fixedDeltaTime
            );

            body.MovePosition(nextPosition);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 bottom = transform.position;

        Vector3 top = bottom +
            Vector3.up * travelHeight;

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(bottom, top);
        Gizmos.DrawWireCube(top, new Vector3(3f, 0.4f, 0f));
    }
}