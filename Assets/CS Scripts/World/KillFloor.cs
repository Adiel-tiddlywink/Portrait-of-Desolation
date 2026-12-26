using UnityEngine;

public class KillFloor : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
        if (playerHealth != null && !playerHealth.IsDead)
        {
            // Deal maxHealth with zero knockback to trigger an instant respawn
            playerHealth.TakeDamage(playerHealth.maxHealth, Vector2.zero, gameObject.name);
        }
    }
}
