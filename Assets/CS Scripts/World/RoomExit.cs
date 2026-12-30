using System.Collections;
using UnityEngine;

// Handles Hollow Knight-style side-opening room transitions with a fade and walk-in
public class RoomExit : MonoBehaviour
{
    [Header("Room References")]
    public GameObject currentRoom;
    public GameObject nextRoom;
    public Transform spawnPoint;
    public CanvasGroup fadeScreen;

    [Header("Feel")]
    public float walkDirection = 1f;   // 1 = leaving right, -1 = leaving left
    public float fadeTime = 0.25f;
    public float blackTime = 0.2f;
    public float walkInTime = 0.25f;

    public static bool IsTransitioning { get; private set; }

    private void Start()
    {
        if (fadeScreen != null)
        {
            fadeScreen.alpha = 0f;
            fadeScreen.blocksRaycasts = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (IsTransitioning || RoomConnections.IsTransitioning) return;
        if (!other.CompareTag("Player")) return;

        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
        if (health != null && health.IsDead) return;

        PlayerMovement movement = other.GetComponentInParent<PlayerMovement>();
        if (movement == null || !movement.enabled) return;

        // Run on the player so the coroutine keeps running after currentRoom disables
        movement.StartCoroutine(Transition(movement, health));
    }

    private IEnumerator Transition(PlayerMovement movement, PlayerHealth health)
    {
        IsTransitioning = true;

        Transform player = movement.transform;
        Rigidbody2D body = player.GetComponent<Rigidbody2D>();
        PlayerAttack attack = player.GetComponent<PlayerAttack>();
        CameraFollow follow = CameraFollow.Instance;

        float originalGravity = body != null ? body.gravityScale : 3f;

        try
        {
            // Disable player controls, gravity, and camera follow
            movement.enabled = false;
            if (attack != null) attack.enabled = false;
            if (follow != null) follow.enabled = false;

            if (body != null)
            {
                body.gravityScale = 0f;
                body.linearVelocity = new Vector2(walkDirection * movement.speed, 0f);
            }

            // Walk out of the room while fading to black
            yield return Fade(0f, 1f);

            // Swap rooms, update positions, and update respawn + save state
            if (body != null) body.linearVelocity = Vector2.zero;
            if (nextRoom != null) nextRoom.SetActive(true);

            if (spawnPoint != null)
            {
                player.position = spawnPoint.position;
                if (body != null) body.position = spawnPoint.position;
                Physics2D.SyncTransforms();

                if (health != null)
                {
                    health.SetRespawnPoint(spawnPoint);
                }

                if (SaveManager.Instance != null && nextRoom != null)
                {
                    SaveManager.Instance.SetCheckpoint(nextRoom.name, spawnPoint.position);
                    SaveManager.Instance.SaveGame();
                }
            }

            if (currentRoom != null) currentRoom.SetActive(false);

            if (follow != null)
            {
                follow.SnapToTarget();
                follow.enabled = true;
            }

            yield return new WaitForSeconds(blackTime);

            // Walk into the new room while fading back in
            if (body != null) body.linearVelocity = new Vector2(walkDirection * movement.speed, 0f);
            movement.StartCoroutine(Fade(1f, 0f));
            yield return new WaitForSeconds(walkInTime);

            // Small cooldown before restoring controls so triggers don't re-fire
            yield return new WaitForSeconds(0.15f);
        }
        finally
        {
            // Always restore gravity, controls, and transition lock even if interrupted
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
}
