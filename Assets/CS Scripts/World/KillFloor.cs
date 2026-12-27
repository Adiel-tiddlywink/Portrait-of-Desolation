using UnityEngine;

public class KillFloor : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        KillPlayer(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        KillPlayer(other);
    }

    private void KillPlayer(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
        if (playerHealth != null && !playerHealth.IsDead)
        {
            playerHealth.TakeDamage(playerHealth.maxHealth, Vector2.zero, gameObject.name, true);
        }
    }
}
