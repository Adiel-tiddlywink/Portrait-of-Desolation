using FMODUnity;
using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
    [Header("Interaction Events")]
    public UnityEvent onInteract;

    [Header("Optional One-Time Item Settings")]
    public string oneTimeId;
    public EventReference interactSound;

    private bool isPlayerInRange;

    private void OnEnable()
    {
        // Hide automatically if this one-time item was already collected in SaveData
        if (!string.IsNullOrEmpty(oneTimeId) && SaveManager.Instance != null && SaveManager.Instance.HasFlag(oneTimeId))
        {
            gameObject.SetActive(false);
        }
    }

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
        if (!interactSound.IsNull)
        {
            RuntimeManager.PlayOneShot(interactSound, transform.position);
        }

        onInteract.Invoke();
        Debug.Log($"Interacted with {name}");

        // Save flag and hide if this is a one-time pickup
        if (!string.IsNullOrEmpty(oneTimeId))
        {
            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.SetFlag(oneTimeId);
                SaveManager.Instance.SaveGame();
            }
            gameObject.SetActive(false);
        }
    }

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
