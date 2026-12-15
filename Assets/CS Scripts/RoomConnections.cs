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
        // Put the player at the other door.
        GameObject player = GameObject.FindWithTag("Player");
        player.transform.position = exitPoint.position;

        // "!" means "the opposite" (true becomes false, false becomes true).
        // If Room_01 is on (true): Room_01 is set to the opposite (off),
        // and Room_02 is set to the same value (on).
        // If Room_01 is off (false), it flips the other way.
        // So exactly one room is on at a time.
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