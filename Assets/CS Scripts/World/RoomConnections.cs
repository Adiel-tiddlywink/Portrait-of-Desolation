using UnityEngine;

public class RoomConnections : MonoBehaviour
{
    [Header("Room References")]
    [Tooltip("The room this door belongs to (will be turned off).")]
    public GameObject currentRoom;

    [Tooltip("The destination room to enter (will be turned on).")]
    public GameObject targetRoom;

    [Tooltip("The door or spawn spot in the target room where the player appears.")]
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
        if (player != null && exitPoint != null)
        {
            player.transform.position = exitPoint.position;
        }

        // Turn off the room you are leaving and turn on the room you are entering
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
