using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public Transform spawnPoint;

    private void Awake()
    {
        // Use this object's position if no spawnPoint is set
        if (spawnPoint == null)
        {
            spawnPoint = transform;
        }
    }

    // Save this bench's position and parent room, then heal to full
    public void ActivateCheckpoint()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null) return;

        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.SetRespawnPoint(spawnPoint, transform.root.gameObject);
            playerHealth.currentHealth = playerHealth.maxHealth;

            if (playerHealth.healthSlider != null)
            {
                playerHealth.healthSlider.value = playerHealth.currentHealth;
            }

            Debug.Log($"Checkpoint saved at {name}!");
        }
    }
}
