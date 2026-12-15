using UnityEngine;

public class Interactable : MonoBehaviour
{
    // An object that gets turned on when you interact.
    public GameObject capsule;

    // Another object that gets turned on when you interact.
    public GameObject player;

    // True only while the player is inside the trigger.
    private bool isPlayerInRange;

    void Update()
    {
        // Press E while close to interact.
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E)) Interact();
    }

    public void Interact()
    {
        // The "if" checks skip empty slots so there are no errors.
        if (capsule) capsule.SetActive(true);
        if (player) player.SetActive(true);
        Debug.Log("Interacted with " + name);
    }

    // The 2D versions are needed in a 2D game.
    // "other" is whatever just entered the trigger area.
    void OnTriggerEnter2D(Collider2D other)
    {
        // Only the player counts.
        if (other.CompareTag("Player")) isPlayerInRange = true;
    }

    // Runs when something leaves the trigger area.
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) isPlayerInRange = false;
    }
}