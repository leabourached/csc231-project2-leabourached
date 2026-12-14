using UnityEngine;

public class BossEyeTrigger : MonoBehaviour
{
    public BossEyeAnchor eyeAnchor;

    private bool activated;

    private void OnTriggerStay2D(Collider2D other)
    {
        if (activated || eyeAnchor == null)
            return;

        PlayerHealth player =
            other.GetComponentInParent<PlayerHealth>();

        if (player == null || player.IsDead)
            return;

        activated = true;

        eyeAnchor.Activate();
    }
}