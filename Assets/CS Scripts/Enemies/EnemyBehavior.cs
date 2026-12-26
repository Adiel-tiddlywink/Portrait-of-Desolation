using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 3.5f;
    public float chaseRange = 8f;
    public float gravity = 3f;
    public float turnaroundDelay = 0.45f;

    [Header("Combat & Knockback")]
    public int contactDamage = 1;
    public float knockbackForceX = 10f;
    public float knockbackForceY = 6f;

    [Header("Ground & Wall Detection")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    public float fallPushDuration = 0.2f;
    public float wallCheckDistance = 0.6f;

    private Rigidbody2D rb;
    private EnemyHealth enemyHealth;
    private Transform player;
    private bool wasGrounded;
    private float fallPushTimer;
    private float fallDirectionX;
    private float currentDirectionX = 1f;
    private float turnaroundTimer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyHealth = GetComponent<EnemyHealth>();
        rb.gravityScale = gravity;
        rb.freezeRotation = true;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;

            // Ignore solid collisions with player so enemies don't push them around, keep triggers for damage
            Collider2D[] enemyCols = GetComponentsInChildren<Collider2D>();
            Collider2D[] playerCols = playerObj.GetComponentsInChildren<Collider2D>();
            foreach (var eCol in enemyCols)
            {
                if (eCol.isTrigger) continue;
                foreach (var pCol in playerCols)
                {
                    if (pCol.isTrigger) continue;
                    Physics2D.IgnoreCollision(eCol, pCol, true);
                }
            }
        }
        else
        {
            Debug.LogWarning($"{gameObject.name}: No GameObject with tag Player found!");
        }
    }

    void FixedUpdate()
    {
        if (player == null) return;

        // Pause AI movement briefly while knocked back so horizontal knockback isn't overwritten
        if (enemyHealth != null && enemyHealth.IsKnockedBack) return;

        bool isGrounded = groundCheck != null
            ? Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer)
            : Mathf.Abs(rb.linearVelocity.y) < 0.05f;

        float horizontalDelta = player.position.x - transform.position.x;
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        // Small forward push when walking off ledges so the collider doesn't get stuck on corners
        if (wasGrounded && !isGrounded)
        {
            fallPushTimer = fallPushDuration;
            fallDirectionX = Mathf.Sign(horizontalDelta);
        }
        wasGrounded = isGrounded;

        if (!isGrounded && fallPushTimer > 0f)
        {
            fallPushTimer -= Time.fixedDeltaTime;
            rb.linearVelocity = new Vector2(fallDirectionX * (speed * 0.5f), rb.linearVelocity.y);
            return;
        }

        // 0.2f deadzone stops sprite from rapidly flipping back and forth when overlapping player
        float desiredDirectionX = Mathf.Sign(horizontalDelta);
        if (desiredDirectionX != currentDirectionX && Mathf.Abs(horizontalDelta) > 0.2f)
        {
            turnaroundTimer += Time.fixedDeltaTime;
            if (turnaroundTimer >= turnaroundDelay)
            {
                currentDirectionX = desiredDirectionX;
                turnaroundTimer = 0f;
            }
        }
        else
        {
            turnaroundTimer = 0f;
        }

        // Stop horizontal push if a wall or low platform blocks the enemy's path (ignoring own colliders)
        bool isWallBlocked = false;
        RaycastHit2D[] hits = Physics2D.RaycastAll(
            transform.position,
            Vector2.right * currentDirectionX,
            wallCheckDistance,
            groundLayer
        );
        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider != null && !hit.collider.isTrigger && !hit.collider.transform.IsChildOf(transform))
            {
                isWallBlocked = true;
                break;
            }
        }

        if (distanceToPlayer < chaseRange)
        {
            transform.localScale = new Vector3(currentDirectionX, 1f, 1f);
            float moveX = isWallBlocked ? 0f : currentDirectionX * speed;
            rb.linearVelocity = new Vector2(moveX, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
    }

    // Using Stay instead of Enter so standing inside an enemy still damages the player once i-frames wear off
    void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
        if (playerHealth != null && !playerHealth.IsInvincible)
        {
            float knockbackDir = Mathf.Sign(other.transform.position.x - transform.position.x);
            if (knockbackDir == 0f) knockbackDir = currentDirectionX;

            Vector2 knockbackVelocity = new Vector2(knockbackDir * knockbackForceX, knockbackForceY);
            playerHealth.TakeDamage(contactDamage, knockbackVelocity, gameObject.name);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseRange);

        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }

        Gizmos.color = Color.red;
        Gizmos.DrawLine(
            transform.position,
            transform.position + Vector3.right * currentDirectionX * wallCheckDistance
        );
    }
}