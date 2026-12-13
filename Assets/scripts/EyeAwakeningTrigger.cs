using UnityEngine;

public class EyeAwakeningTrigger : MonoBehaviour
{
    public AncientEye ancientEye;

    private bool triggered;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered || !other.CompareTag("Player"))
            return;

        if (ancientEye == null)
            return;

        triggered = true;
        ancientEye.OpenEye();
    }
}