using UnityEngine;
public class BossStartArea : MonoBehaviour
{
    public ForestHeart heart;
    void OnTriggerStay2D(Collider2D other)
    {
        var player = other.GetComponentInParent<PlayerHealth>();
        if (player != null && heart != null) heart.Begin(player);
    }
}
