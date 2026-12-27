using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health & Invincibility")]
    public int maxHealth = 5;
    public int currentHealth;
    public float invincibilityDuration = 1.2f;
    public float knockbackLockDuration = 0.2f;

    [Header("Death & Respawn")]
    public Transform respawnPoint; // Falls back to starting position if left empty
    public GameObject currentRoom; // Assign your starting room (e.g. Room_01) in the Inspector
    public float respawnDelay = 0.35f;

    [Header("UI Reference")]
    public Slider healthSlider;

    public bool IsInvincible { get; private set; }
    public bool IsKnockedBack { get; private set; }
    public bool IsDead { get; private set; }

    private Rigidbody2D rigidBody;
    private SpriteRenderer spriteRenderer;
    private Vector3 defaultSpawnPosition;
    private GameObject respawnRoom;

    private void Start()
    {
        currentHealth = maxHealth;
        rigidBody = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        defaultSpawnPosition = transform.position;
        respawnRoom = currentRoom;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    public void TakeDamage(int damage, Vector2 knockbackVelocity, string attackerName = "Enemy", bool ignoreInvincibility = false)
    {
        if ((!ignoreInvincibility && IsInvincible) || IsDead || currentHealth <= 0) return;

        // Kick the player out of dialogue if an enemy hits them mid-conversation
        if (DialogueManager.IsTalking && DialogueManager.Instance != null)
        {
            DialogueManager.Instance.ForceClose();
        }

        currentHealth = Mathf.Clamp(currentHealth - damage, 0, maxHealth);
        Debug.Log($"Player took {damage} damage from {attackerName}! Health: {currentHealth}/{maxHealth}");

        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

        // Heavy Hollow Knight-style hitstop and camera shake when taking damage (skip on out-of-bounds respawn)
        if (!ignoreInvincibility)
        {
            if (Hitstop.Instance != null) Hitstop.Instance.Freeze(0.08f);
            if (CameraFollow.Instance != null) CameraFollow.Instance.Shake(0.25f, 0.35f);
        }

        if (currentHealth <= 0)
        {
            StopAllCoroutines(); // Cancel any active blink/knockback coroutines immediately
            StartCoroutine(DeathAndRespawnRoutine());
            return;
        }

        if (rigidBody != null)
        {
            rigidBody.linearVelocity = knockbackVelocity;
        }

        StartCoroutine(KnockbackRoutine());
        StartCoroutine(InvincibilityRoutine());
    }

    private IEnumerator DeathAndRespawnRoutine()
    {
        IsDead = true;
        IsInvincible = true;
        IsKnockedBack = false;
        Debug.Log("Player died! Respawning...");

        if (rigidBody != null)
        {
            rigidBody.linearVelocity = Vector2.zero;
            rigidBody.simulated = false;
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = false;
        }

        yield return new WaitForSeconds(respawnDelay);

        // Switch back to the bench's room (or starting room) if the player died in a different room
        if (respawnRoom != null)
        {
            if (currentRoom != null && currentRoom != respawnRoom)
            {
                currentRoom.SetActive(false);
            }
            respawnRoom.SetActive(true);
            currentRoom = respawnRoom;
        }

        transform.position = respawnPoint != null ? respawnPoint.position : defaultSpawnPosition;
        currentHealth = maxHealth;

        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

        if (rigidBody != null)
        {
            rigidBody.simulated = true;
            rigidBody.linearVelocity = Vector2.zero;
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
        }

        IsDead = false;
        StartCoroutine(InvincibilityRoutine()); // Brief spawn protection against enemies
    }

    public void SetRespawnPoint(Transform newSpawnPoint, GameObject newRespawnRoom = null)
    {
        respawnPoint = newSpawnPoint;
        respawnRoom = newRespawnRoom;
        currentRoom = newRespawnRoom;
    }

    private IEnumerator KnockbackRoutine()
    {
        IsKnockedBack = true;
        yield return new WaitForSeconds(knockbackLockDuration);
        IsKnockedBack = false;
    }

    private IEnumerator InvincibilityRoutine()
    {
        IsInvincible = true;
        float elapsed = 0f;

        while (elapsed < invincibilityDuration)
        {
            if (spriteRenderer != null)
                spriteRenderer.enabled = !spriteRenderer.enabled;

            yield return new WaitForSeconds(0.1f);
            elapsed += 0.1f;
        }

        // Guarantee sprite visibility if the loop ends on a hidden blink frame
        if (spriteRenderer != null)
            spriteRenderer.enabled = true;

        IsInvincible = false;
    }
}
