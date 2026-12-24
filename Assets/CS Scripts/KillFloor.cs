using UnityEngine;

public class KillFloor : MonoBehaviour
{
    // Unity calls this when anything enters the invisible pit/spike trigger area.
    void OnTriggerEnter2D(Collider2D other)
    {
        // Only the player triggers a respawn.
        if (!other.CompareTag("Player")) return;

        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
        if (playerHealth != null && !playerHealth.IsDead)
        {
            // Deal full maxHealth damage with zero knockback to trigger immediate death/respawn.
            playerHealth.TakeDamage(playerHealth.maxHealth, Vector2.zero, gameObject.name);
        }
    }
}
