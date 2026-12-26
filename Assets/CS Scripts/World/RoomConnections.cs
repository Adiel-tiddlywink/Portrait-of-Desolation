using UnityEngine;

public class RoomConnections : MonoBehaviour
{
    [Header("Room References")]
    public GameObject currentRoom;
    public GameObject targetRoom;
    public Transform exitPoint;

    private bool isPlayerInRange;

    private void Update()
    {
        if (PauseMenu.IsGamePaused || DialogueManager.IsTalking) return;

        if (isPlayerInRange && Input.GetKeyDown(KeyCode.UpArrow))
        {
            UseDoor();
        }
    }

    public void UseDoor()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            if (exitPoint != null)
            {
                player.transform.position = exitPoint.position;
            }

            // Track the new active room so respawning turns off the right room
            PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.currentRoom = targetRoom;
            }
        }

        if (currentRoom != null) currentRoom.SetActive(false);
        if (targetRoom != null) targetRoom.SetActive(true);
    }

    // Reset range flag when room disables because OnTriggerExit2D won't fire on inactive objects
    private void OnDisable()
    {
        isPlayerInRange = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) isPlayerInRange = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) isPlayerInRange = false;
    }
}
