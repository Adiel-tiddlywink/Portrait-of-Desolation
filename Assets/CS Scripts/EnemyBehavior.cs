using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    [Header("Movement Settings")]
    // How fast the enemy walks toward the player, in units per second.
    public float speed = 3.5f;

    // How close the player must get before the enemy starts chasing.
    public float chaseRange = 8f;

    // Multiplier on Unity's normal gravity so the enemy falls cleanly off ledges.
    public float gravity = 3f;

    // How long (in seconds) the enemy keeps walking past the player before turning around.
    public float turnaroundDelay = 0.45f;

    [Header("Combat & Knockback")]
    // How much health the player loses when touching this enemy.
    public int contactDamage = 1;

    // How hard the player gets launched sideways when hit.
    public float knockbackForceX = 10f;

    // How high the player gets popped upward when hit.
    public float knockbackForceY = 6f;

    [Header("Ground & Edge Fix")]
    // Optional point at the enemy's feet to check if it is touching the floor.
    public Transform groundCheck;

    // Size of the invisible circle used to detect the floor at groundCheck.
    public float groundCheckRadius = 0.2f;

    // Which Unity layers count as solid ground.
    public LayerMask groundLayer;

    // Brief forward push when stepping off a ledge so the enemy clears the corner cleanly.
    public float fallPushDuration = 0.2f;

    // Cached references and internal state trackers.
    private Rigidbody2D rb;
    private Transform player;
    private bool wasGrounded;
    private float fallPushTimer;
    private float fallDirectionX;
    private float currentDirectionX = 1f;
    private float turnaroundTimer;

    void Start()
    {
        // Grab the Rigidbody2D, set its gravity, and lock rotation so it never tips over.
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = gravity;
        rb.freezeRotation = true;

        // Find the player by tag so we know where to chase.
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;

            // Tell Unity's physics engine to ignore physical collisions between all solid
            // colliders on the enemy and player, so the player passes right through instead
            // of getting pushed around. Triggers are skipped so contact damage still works.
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
            // Warn in the Console if no object in the scene has the "Player" tag.
            Debug.LogWarning($"{gameObject.name}: No GameObject with tag Player found!");
        }
    }

    void FixedUpdate()
    {
        // Stop early if there is no player to chase.
        if (player == null) return;

        // Check if the enemy is standing on the ground (using groundCheck if set, or vertical speed).
        bool isGrounded = groundCheck != null
            ? Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer)
            : Mathf.Abs(rb.linearVelocity.y) < 0.05f;

        // Measure sideways distance and total straight-line distance to the player.
        float horizontalDelta = player.position.x - transform.position.x;
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        // If the enemy just stepped off a ledge this frame, start the brief ledge-clearing push.
        if (wasGrounded && !isGrounded)
        {
            fallPushTimer = fallPushDuration;
            fallDirectionX = Mathf.Sign(horizontalDelta);
        }
        wasGrounded = isGrounded;

        // While the ledge-clearing timer is active, nudge forward at half speed so it doesn't snag.
        if (!isGrounded && fallPushTimer > 0f)
        {
            fallPushTimer -= Time.fixedDeltaTime;
            rb.linearVelocity = new Vector2(fallDirectionX * (speed * 0.5f), rb.linearVelocity.y);
            return;
        }

        // Wait for turnaroundDelay seconds before flipping around after walking past the player.
        // The 0.2f deadzone stops rapid left-right jitter when directly overlapping.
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

        // Chase the player when inside chaseRange; otherwise stand still horizontally.
        if (distanceToPlayer < chaseRange)
        {
            rb.linearVelocity = new Vector2(currentDirectionX * speed, rb.linearVelocity.y);
            transform.localScale = new Vector3(currentDirectionX, 1f, 1f);
        }
        else
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
    }

    // Unity calls this every physics frame while the player overlaps the enemy's trigger collider.
    // Using Stay instead of Enter means if invincibility frames expire while still touching,
    // the player immediately takes damage again instead of having to leave and re-enter.
    void OnTriggerStay2D(Collider2D other)
    {
        // Only hurt objects tagged "Player".
        if (!other.CompareTag("Player")) return;

        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
        if (playerHealth != null && !playerHealth.IsInvincible)
        {
            // Push the player away from the enemy's center (or in the enemy's facing direction if dead-center).
            float knockbackDir = Mathf.Sign(other.transform.position.x - transform.position.x);
            if (knockbackDir == 0f) knockbackDir = currentDirectionX;

            Vector2 knockbackVelocity = new Vector2(knockbackDir * knockbackForceX, knockbackForceY);
            playerHealth.TakeDamage(contactDamage, knockbackVelocity, gameObject.name);
        }
    }

    // Draws colored helper circles in the Scene view when this enemy is selected.
    void OnDrawGizmosSelected()
    {
        // Yellow circle = chase range.
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseRange);

        // Green circle = ground check radius at feet.
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
