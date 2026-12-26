using UnityEngine;

public class RoomConnections : MonoBehaviour
{
    [Header("Room References")]
    public GameObject room01;
    public GameObject room02;

    [Tooltip("The door in the target room where the player spawns.")]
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

        // Toggle room states so only the destination room stays active
        bool isRoom01Active = room01.activeSelf;
        room01.SetActive(!isRoom01Active);
        room02.SetActive(isRoom01Active);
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
