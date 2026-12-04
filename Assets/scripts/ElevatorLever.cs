using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

public class ElevatorLever : MonoBehaviour
{
    [Header("Elevator Reference")]
    [SerializeField] private MagicalElevator elevator;

    [Header("Lever Animation")]
    [SerializeField] private SpriteRenderer leverRenderer;
    [SerializeField] private Sprite[] leverFrames;
    [SerializeField] private float frameDuration = 0.1f;

    [Header("Interaction Prompt")]
    [SerializeField] private GameObject interactionPrompt;

    private HashSet<Collider2D> nearbyPlayerColliders =
        new HashSet<Collider2D>();

    private bool isActivated;

    private void Start()
    {
        if (leverRenderer == null)
            leverRenderer = GetComponent<SpriteRenderer>();

        if (leverRenderer != null &&
            leverFrames != null &&
            leverFrames.Length > 0)
        {
            leverRenderer.sprite = leverFrames[0];
        }

        ShowPrompt(false);
    }

    private void Update()
    {
        bool canInteract =
            nearbyPlayerColliders.Count > 0 &&
            !isActivated &&
            elevator != null &&
            !elevator.IsMoving &&
            Time.timeScale > 0f;

        if (DialogueManager.Instance != null &&
            DialogueManager.Instance.IsDialogueActive)
        {
            canInteract = false;
        }

        ShowPrompt(canInteract);

        if (!canInteract)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            StartCoroutine(ActivateLever());
        }
    }

    private IEnumerator ActivateLever()
    {
        isActivated = true;

        ShowPrompt(false);

        // Play the lever animation forward.
        for (int i = 0; i < leverFrames.Length; i++)
        {
            leverRenderer.sprite = leverFrames[i];

            yield return new WaitForSeconds(frameDuration);
        }

        // Start the elevator cycle.
        elevator.ActivateElevator();

        // Wait until the elevator returns.
        yield return new WaitUntil(
            () => !elevator.IsMoving
        );

        // Play the lever animation backward.
        for (int i = leverFrames.Length - 1; i >= 0; i--)
        {
            leverRenderer.sprite = leverFrames[i];

            yield return new WaitForSeconds(frameDuration);
        }

        isActivated = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            nearbyPlayerColliders.Add(other);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        nearbyPlayerColliders.Remove(other);
    }

    private void ShowPrompt(bool show)
    {
        if (interactionPrompt != null)
            interactionPrompt.SetActive(show);
    }

    private void OnDisable()
    {
        ShowPrompt(false);
        nearbyPlayerColliders.Clear();
    }
}