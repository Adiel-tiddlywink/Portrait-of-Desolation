using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using FMODUnity;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health & i-Frames")]
    public int maxHealth = 5;
    public int currentHealth;
    public float invincibilityDuration = 1.2f;
    public float knockbackLockDuration = 0.2f;

    [Header("Audio")]
    public EventReference hurtSound;

    [Header("Death & Respawn")]
    public Transform respawnPoint;
    public float respawnDelay = 1.0f;

    [Header("UI Reference")]
    public Slider healthSlider;

    public bool IsInvincible { get; private set; }
    public bool IsKnockedBack { get; private set; }
    public bool IsDead { get; private set; }

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Vector3 fallbackSpawnPosition;
    private Coroutine invincibilityCoroutine;

    void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        fallbackSpawnPosition = transform.position;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    public void TakeDamage(int damage, Vector2 knockbackVelocity, string attackerName = "Enemy")
    {
        if (IsInvincible || IsDead || currentHealth <= 0) return;

        // Close any active dialogue box so the player doesn't get soft-locked
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.ForceClose();
        }

        if (!hurtSound.IsNull)
        {
            RuntimeManager.PlayOneShot(hurtSound);
        }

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

        if (invincibilityCoroutine != null) StopCoroutine(invincibilityCoroutine);
        invincibilityCoroutine = StartCoroutine(InvincibilityRoutine());
    }

    // Bypasses invincibility frames for instant hazards like KillFloors
    public void Die()
    {
        if (IsDead) return;

        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.ForceClose();
        }

        if (!hurtSound.IsNull)
        {
            RuntimeManager.PlayOneShot(hurtSound);
        }

        currentHealth = 0;
        if (healthSlider != null)
        {
            healthSlider.value = 0;
        }

        StartCoroutine(DeathAndRespawnRoutine());
    }

    private IEnumerator DeathAndRespawnRoutine()
    {
        IsDead = true;
        IsInvincible = true;
        IsKnockedBack = false;
        Debug.Log("Player died! Respawning...");

        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.RecordDeath();
        }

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

        Vector3 targetPos = respawnPoint != null ? respawnPoint.position : fallbackSpawnPosition;
        transform.position = targetPos;
        if (rb != null) rb.position = targetPos;
        Physics2D.SyncTransforms();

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

        if (invincibilityCoroutine != null) StopCoroutine(invincibilityCoroutine);
        invincibilityCoroutine = StartCoroutine(InvincibilityRoutine());
    }

    public void SetRespawnPoint(Transform newSpawnPoint)
    {
        respawnPoint = newSpawnPoint;
        if (newSpawnPoint != null)
        {
            fallbackSpawnPosition = newSpawnPoint.position;
        }
    }

    public void SetRespawnPosition(Vector3 newPosition)
    {
        respawnPoint = null;
        fallbackSpawnPosition = newPosition;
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

        if (spriteRenderer != null)
            spriteRenderer.enabled = true;

        IsInvincible = false;
    }
}
