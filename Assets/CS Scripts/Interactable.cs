using UnityEngine;

public class Interactable : MonoBehaviour
{
    public GameObject capsule;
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
    // Collider means the object is colliding with another object.
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) isPlayerInRange = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) isPlayerInRange = false;
    }
}