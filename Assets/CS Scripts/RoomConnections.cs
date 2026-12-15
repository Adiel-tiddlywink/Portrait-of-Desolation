using UnityEngine;

public class RoomConnections : MonoBehaviour
{
    // The two rooms in the scene. Drag the room objects in, not the doors.
    public GameObject Room_01;
    public GameObject Room_02;

    // The door in the other room, where the player appears.
    public Transform exitPoint;

    // True only while the player is standing at this door.
    private bool isPlayerInRange;

    void Update()
    {
        // Press E, S, or Down at the door to switch rooms.
        if (isPlayerInRange && (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))) UseDoor();
    }

    void UseDoor()
    {
        // Move the player to the other door first.
        GameObject player = GameObject.FindWithTag("Player");
        player.transform.position = exitPoint.position;

        // Swap which room is on.
        bool isRoom1Active = Room_01.activeSelf;
        Room_01.SetActive(!isRoom1Active);
        Room_02.SetActive(isRoom1Active);
    }

    // Runs when the room turns off. Resets the "player is near" flag.
    void OnDisable()
    {
        isPlayerInRange = false;
    }

    // The player walked into the door's trigger area.
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) isPlayerInRange = true;
    }

    // The player walked away from the door.
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) isPlayerInRange = false;
    }
}