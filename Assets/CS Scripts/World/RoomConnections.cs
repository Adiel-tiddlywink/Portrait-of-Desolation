using System.Collections;
using UnityEngine;

// Handles door transitions with a fade-to-black screen when pressing UpArrow inside a door trigger
public class RoomConnections : MonoBehaviour
{
    [Header("Room References")]
    public GameObject currentRoom;
    public GameObject targetRoom;
    public Transform exitPoint;
    public CanvasGroup fadeScreen;

    [Header("Fade Settings")]
    public float fadeTime = 0.25f;
    public float blackTime = 0.2f;

    public static bool IsTransitioning { get; private set; }
    private bool isPlayerInRange;

    private void Start()
    {
        if (fadeScreen != null)
        {
            fadeScreen.alpha = 0f;
            fadeScreen.blocksRaycasts = false;
        }
    }

    private void Update()
    {
        if (IsTransitioning) return;
        if (PauseMenu.IsGamePaused || DialogueManager.IsTalking) return;

        if (isPlayerInRange && Input.GetKeyDown(KeyCode.UpArrow))
        {
            UseDoor();
        }
    }

    public void UseDoor()
    {
        if (IsTransitioning || DialogueManager.IsTalking) return;

        GameObject player = GameObject.FindWithTag("Player");
        if (player == null) return;

        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        if (playerHealth != null && playerHealth.IsDead) return;

        PlayerMovement movement = player.GetComponent<PlayerMovement>();
        if (movement == null || !movement.enabled) return;

        // Run on the player so the coroutine keeps running after currentRoom disables
        movement.StartCoroutine(DoorTransition(movement, playerHealth));
    }

    private IEnumerator DoorTransition(PlayerMovement movement, PlayerHealth playerHealth)
    {
        IsTransitioning = true;
        isPlayerInRange = false;

        Transform player = movement.transform;
        Rigidbody2D body = player.GetComponent<Rigidbody2D>();
        PlayerAttack attack = player.GetComponent<PlayerAttack>();
        CameraFollow follow = CameraFollow.Instance;

        float originalGravity = body != null ? body.gravityScale : 3f;

        try
        {
            // Freeze movement, attacks, and camera tracking during the fade
            movement.enabled = false;
            if (attack != null) attack.enabled = false;
            if (follow != null) follow.enabled = false;

            if (body != null)
            {
                body.gravityScale = 0f;
                body.linearVelocity = Vector2.zero;
            }

            // 1. Fade screen to black
            yield return Fade(0f, 1f);

            // 2. Swap rooms, teleport player, and update respawn + save state
            if (targetRoom != null) targetRoom.SetActive(true);

            if (exitPoint != null)
            {
                player.position = exitPoint.position;
                if (body != null)
                {
                    body.position = exitPoint.position;
                    body.linearVelocity = Vector2.zero;
                }
                Physics2D.SyncTransforms();

                if (playerHealth != null)
                {
                    playerHealth.SetRespawnPoint(exitPoint);
                }

                if (SaveManager.Instance != null && targetRoom != null)
                {
                    SaveManager.Instance.SetCheckpoint(targetRoom.name, exitPoint.position);
                    SaveManager.Instance.SaveGame();
                }
            }

            if (currentRoom != null) currentRoom.SetActive(false);

            if (follow != null)
            {
                follow.SnapToTarget();
                follow.enabled = true;
            }

            // 3. Hold in darkness briefly, then fade back in
            yield return new WaitForSeconds(blackTime);
            yield return Fade(1f, 0f);

            yield return new WaitForSeconds(0.15f);
        }
        finally
        {
            // Always restore controls and unlock transitions even if interrupted
            if (body != null) body.gravityScale = originalGravity;
            if (movement != null) movement.enabled = true;
            if (attack != null) attack.enabled = true;
            IsTransitioning = false;
        }
    }

    private IEnumerator Fade(float from, float to)
    {
        if (fadeScreen == null) yield break;

        float elapsed = 0f;
        while (elapsed < fadeTime)
        {
            elapsed += Time.deltaTime;
            fadeScreen.alpha = Mathf.Lerp(from, to, elapsed / fadeTime);
            yield return null;
        }

        fadeScreen.alpha = to;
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
