using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health & i-Frames")]
    // Maximum number of hits the player can survive before dying.
    public int maxHealth = 5;

    // Current remaining health (visible in the Inspector for easy testing).
    public int currentHealth;

    // How long (in seconds) the player flashes and cannot be hit again after taking damage.
    public float invincibilityDuration = 1.2f;

    // How long (in seconds) player movement is locked during knockback so input doesn't cancel it.
    public float knockbackLockDuration = 0.2f;

    [Header("Death & Respawn")]
    // Optional spawn marker. Leave empty to respawn where the player started the room.
    public Transform respawnPoint;

    // How long (in seconds) the player stays hidden after dying before reappearing.
    public float respawnDelay = 1.0f;

    [Header("UI Reference")]
    // The UI Slider bar that displays current health on screen.
    public Slider healthSlider;

    // Public read-only flags so other scripts (like PlayerMovement and EnemyBehavior) can check status.
    public bool IsInvincible { get; private set; }
    public bool IsKnockedBack { get; private set; }
    public bool IsDead { get; private set; }

    // Cached components and fallback starting position.
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Vector3 defaultSpawnPosition;

    void Start()
    {
        // Start at full health and record where the player stood when the scene began.
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        defaultSpawnPosition = transform.position;

        // Set up the UI health slider to match maxHealth.
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    // Called by enemies or hazards to subtract health and launch the player backward.
    public void TakeDamage(int damage, Vector2 knockbackVelocity, string attackerName = "Enemy")
    {
        // Ignore hits while invincible, already dead, or out of health.
        if (IsInvincible || IsDead || currentHealth <= 0) return;

        // Subtract damage and clamp between 0 and maxHealth so health never goes negative.
        currentHealth = Mathf.Clamp(currentHealth - damage, 0, maxHealth);
        Debug.Log($"Player took {damage} damage from {attackerName}! Health: {currentHealth}/{maxHealth}");

        // Update the UI health bar.
        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

        // If health hit zero, start death and respawn instead of knockback.
        if (currentHealth <= 0)
        {
            StartCoroutine(DeathAndRespawnRoutine());
            return;
        }

        // Launch the player with the knockback velocity passed in by the attacker.
        if (rb != null)
        {
            rb.linearVelocity = knockbackVelocity;
        }

        // Start temporary movement lock and invincibility flashing.
        StartCoroutine(KnockbackRoutine());
        StartCoroutine(InvincibilityRoutine());
    }

    // Handles hiding the player, waiting, refilling health, and teleporting back to spawn.
    private IEnumerator DeathAndRespawnRoutine()
    {
        IsDead = true;
        IsInvincible = true;
        IsKnockedBack = false;
        Debug.Log("Player died! Respawning...");

        // Freeze physics and hide the sprite while dead.
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = false;
        }

        // Wait for the respawn delay before bringing the player back.
        yield return new WaitForSeconds(respawnDelay);

        // Move back to the assigned respawnPoint, or the starting spot if none is set.
        transform.position = respawnPoint != null ? respawnPoint.position : defaultSpawnPosition;

        // Refill health and update the UI slider.
        currentHealth = maxHealth;
        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

        // Turn physics and visibility back on.
        if (rb != null)
        {
            rb.simulated = true;
            rb.linearVelocity = Vector2.zero;
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
        }

        IsDead = false;

        // Grant brief invincibility after respawning so nearby hazards don't instantly hit again.
        StartCoroutine(InvincibilityRoutine());
    }

    // Lets checkpoints or benches update where the player respawns.
    public void SetRespawnPoint(Transform newSpawnPoint)
    {
        respawnPoint = newSpawnPoint;
    }

    // Temporarily blocks walking input so knockback launches cleanly.
    private IEnumerator KnockbackRoutine()
    {
        IsKnockedBack = true;
        yield return new WaitForSeconds(knockbackLockDuration);
        IsKnockedBack = false;
    }

    // Blinks the player's sprite on and off while invincible.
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

        // Always make sure the sprite ends up visible when invincibility finishes.
        if (spriteRenderer != null)
            spriteRenderer.enabled = true;

        IsInvincible = false;
    }
}
