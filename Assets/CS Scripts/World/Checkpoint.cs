using System.Collections;
using UnityEngine;
using FMODUnity;

// Saves respawn position, refills player health, and displays a brief save indicator when resting
public class Checkpoint : MonoBehaviour
{
    [Header("Checkpoint Settings")]
    public string roomName = "Room_01";
    public Transform spawnPoint;
    public bool requireUpArrow = true;

    [Header("Feedback")]
    public EventReference benchSaveSound;
    public CanvasGroup savedIndicator;
    public float indicatorDuration = 1.5f;

    private bool isPlayerInRange;
    private PlayerHealth cachedHealth;
    private Coroutine indicatorCoroutine;

    private void Start()
    {
        if (savedIndicator != null)
        {
            savedIndicator.alpha = 0f;
            savedIndicator.blocksRaycasts = false;
        }
    }

    private void Update()
    {
        if (!requireUpArrow || !isPlayerInRange) return;
        if (PauseMenu.IsGamePaused || DialogueManager.IsTalking) return;

        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            RestAtBench(cachedHealth);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        isPlayerInRange = true;
        cachedHealth = other.GetComponentInParent<PlayerHealth>();

        if (!requireUpArrow)
        {
            RestAtBench(cachedHealth);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        isPlayerInRange = false;
        cachedHealth = null;
    }

    private void OnDisable()
    {
        isPlayerInRange = false;
        cachedHealth = null;
    }

    public void RestAtBench(PlayerHealth playerHealth)
    {
        Transform targetSpawn = spawnPoint != null ? spawnPoint : transform;

        // Refill health and update respawn point
        if (playerHealth != null)
        {
            playerHealth.SetRespawnPoint(targetSpawn);
            playerHealth.currentHealth = playerHealth.maxHealth;
            if (playerHealth.healthSlider != null)
            {
                playerHealth.healthSlider.value = playerHealth.currentHealth;
            }
        }

        // Write room and coordinates to SaveManager
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.SetCheckpoint(roomName, targetSpawn.position);
            SaveManager.Instance.SaveGame();
        }

        // Play FMOD chime and flash the Canvas save indicator
        if (!benchSaveSound.IsNull)
        {
            RuntimeManager.PlayOneShot(benchSaveSound, transform.position);
        }

        if (savedIndicator != null)
        {
            if (indicatorCoroutine != null) StopCoroutine(indicatorCoroutine);
            indicatorCoroutine = StartCoroutine(ShowSavedRoutine());
        }
    }

    private IEnumerator ShowSavedRoutine()
    {
        savedIndicator.alpha = 1f;
        yield return new WaitForSeconds(indicatorDuration);
        savedIndicator.alpha = 0f;
    }
}
