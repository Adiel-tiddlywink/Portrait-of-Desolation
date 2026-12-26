using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
    [Header("Interaction Events")]
    public UnityEvent onInteract;

    private bool isPlayerInRange;

    private void Update()
    {
        if (PauseMenu.IsGamePaused || DialogueManager.IsTalking) return;

        if (isPlayerInRange && Input.GetKeyDown(KeyCode.UpArrow))
        {
            Interact();
        }
    }

    public void Interact()
    {
        onInteract.Invoke();
        Debug.Log($"Interacted with {name}");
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
