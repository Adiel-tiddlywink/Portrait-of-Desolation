using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health & i-Frames")]
    public int maxHealth = 5;
    public int currentHealth;
    public float invincibilityDuration = 1.2f;
    public float knockbackLockDuration = 0.2f;

    [Header("Death & Respawn")]
    public Transform respawnPoint; // uses starting position if left empty
    public float respawnDelay = 1.0f;

    [Header("UI Reference")]
    public Slider healthSlider;

    public bool IsInvincible { get; private set; }
    public bool IsKnockedBack { get; private set; }
    public bool IsDead { get; private set; }

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Vector3 defaultSpawnPosition;

    void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        defaultSpawnPosition = transform.position;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    public void TakeDamage(int damage, Vector2 knockbackVelocity, string attackerName = "Enemy")
    {
        if (IsInvincible || IsDead || currentHealth <= 0) return;

        currentHealth = Mathf.Clamp(currentHealth - damage, 0, maxHealth);
        Debug.Log($"Player took {damage} damage from {attackerName}! Health: {currentHealth}/{maxHealth}");

        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

        if (currentHealth <= 0)
        {
            StartCoroutine(DeathAndRespawnRoutine());
            return;
        }

        if (rb != null)
        {
            rb.linearVelocity = knockbackVelocity;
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

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = false;
        }

        yield return new WaitForSeconds(respawnDelay);

        transform.position = respawnPoint != null ? respawnPoint.position : defaultSpawnPosition;
        currentHealth = maxHealth;

        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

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
        StartCoroutine(InvincibilityRoutine()); // brief spawn protection
    }

    public void SetRespawnPoint(Transform newSpawnPoint)
    {
        respawnPoint = newSpawnPoint;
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

        // Make sure sprite isn't stuck invisible if the loop ends on an off-blink
        if (spriteRenderer != null)
            spriteRenderer.enabled = true;

        IsInvincible = false;
    }
}
