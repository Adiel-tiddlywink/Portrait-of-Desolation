using System.Collections;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    public Transform attackPoint;
    public GameObject slashVisual;
    public float slashDisplayTime = 0.12f;
    public float attackCooldown = 0.35f;
    public float attackRange = 0.5f;
    public int attackDamage = 1;
    public float pogoBounceForce = 12f;
    public LayerMask enemyLayers;

    private float facingDirection = 1f;
    private float aimDirection = 0f;
    private float nextAttackTime;
    private bool isSwinging;

    private PlayerHealth playerHealth;
    private Rigidbody2D rigidBody;
    private SpriteRenderer slashRenderer;
    private Vector3 baseSlashScale;

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();
        rigidBody = GetComponent<Rigidbody2D>();

        if (slashVisual != null)
        {
            slashRenderer = slashVisual.GetComponent<SpriteRenderer>();
            baseSlashScale = slashVisual.transform.localScale;
            slashVisual.SetActive(false);
        }
    }

    private void Update()
    {
        if (attackPoint == null) return;
        if (PauseMenu.IsGamePaused || DialogueManager.IsTalking) return;
        if (playerHealth != null && playerHealth.IsDead) return;

        // Track horizontal facing direction (remembers last pressed direction)
        if (Input.GetKey(KeyCode.RightArrow)) facingDirection = 1f;
        if (Input.GetKey(KeyCode.LeftArrow)) facingDirection = -1f;

        // Track vertical aim
        aimDirection = 0f;
        if (Input.GetKey(KeyCode.UpArrow)) aimDirection = 1f;
        if (Input.GetKey(KeyCode.DownArrow)) aimDirection = -1f;

        // Only reposition attackPoint when NOT mid-swing so the slash stays locked in place
        if (!isSwinging)
        {
            UpdateAttackPointTransform();
        }

        if (Input.GetKeyDown(KeyCode.X) && Time.time >= nextAttackTime)
        {
            UpdateAttackPointTransform();
            Attack();
        }
    }

    private void UpdateAttackPointTransform()
    {
        if (aimDirection == 0f)
        {
            attackPoint.localPosition = new Vector3(facingDirection * 0.8f, 0f, 0f);
            attackPoint.localRotation = Quaternion.identity;
        }
        else
        {
            attackPoint.localPosition = new Vector3(0f, aimDirection * 1.2f, 0f);
            attackPoint.localRotation = Quaternion.Euler(0f, 0f, 90f);
        }
    }

    private void Attack()
    {
        nextAttackTime = Time.time + attackCooldown;

        if (slashVisual != null)
        {
            StopAllCoroutines();
            StartCoroutine(ShowSlashRoutine());
        }

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

        // Prevent multiple pogo bounces or multiple shakes if a single swing hits multiple enemies
        bool hasBounced = false;
        bool hasHitAnyEnemy = false;

        foreach (Collider2D enemyCollider in hitEnemies)
        {
            if (enemyCollider.isTrigger) continue;

            EnemyHealth health = enemyCollider.GetComponent<EnemyHealth>();
            if (health != null)
            {
                health.TakeDamage(attackDamage, transform.position);
                hasHitAnyEnemy = true;

                if (aimDirection == -1f && !hasBounced)
                {
                    rigidBody.linearVelocity = new Vector2(rigidBody.linearVelocity.x, pogoBounceForce);

                    // Push floating enemies downward so they don't collide into the player mid-bounce
                    Rigidbody2D enemyRb = enemyCollider.GetComponent<Rigidbody2D>();
                    if (enemyRb != null && enemyRb.gravityScale == 0f)
                    {
                        enemyRb.linearVelocity = new Vector2(enemyRb.linearVelocity.x, -6f);
                    }

                    hasBounced = true;
                }
            }
        }

        // Trigger Hollow Knight-style 2-frame hitstop and noticeable screen shake on impact
        if (hasHitAnyEnemy)
        {
            if (Hitstop.Instance != null) Hitstop.Instance.Freeze(0.035f);
            if (CameraFollow.Instance != null) CameraFollow.Instance.Shake(0.12f, 0.2f);
        }
    }

    // Locks the slash direction and smoothly tapers + fades it out over slashDisplayTime
    private IEnumerator ShowSlashRoutine()
    {
        isSwinging = true;
        slashVisual.SetActive(true);

        float elapsed = 0f;
        Color startColor = slashRenderer != null ? slashRenderer.color : Color.white;

        while (elapsed < slashDisplayTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / slashDisplayTime;

            // Taper thickness slightly as the swing finishes
            slashVisual.transform.localScale = new Vector3(
                baseSlashScale.x,
                Mathf.Lerp(baseSlashScale.y, 0.02f, t),
                baseSlashScale.z
            );

            if (slashRenderer != null)
            {
                slashRenderer.color = new Color(startColor.r, startColor.g, startColor.b, Mathf.Lerp(1f, 0f, t));
            }

            yield return null;
        }

        // Reset scale and alpha for the next swing
        slashVisual.transform.localScale = baseSlashScale;
        if (slashRenderer != null)
        {
            slashRenderer.color = new Color(startColor.r, startColor.g, startColor.b, 1f);
        }

        slashVisual.SetActive(false);
        isSwinging = false;
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
