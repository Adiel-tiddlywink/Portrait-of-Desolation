using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    public enum LabEnemyType
    {
        TestSubject,
        SecurityDrone,
        MutatedSpecimen,
        BioProbe
    }

    [Header("Enemy Type")]
    public LabEnemyType enemyType = LabEnemyType.TestSubject;

    [Header("Movement Settings")]
    public float speed = 3.5f;
    public float chaseRange = 8f;
    public float gravity = 3f;
    public float turnaroundDelay = 0.45f;

    [Header("Patrol Settings")]
    public Transform ledgeCheck;
    public float ledgeCheckDistance = 0.6f;

    [Header("Lunge Settings")]
    public float lungeForceX = 6f;
    public float lungeForceY = 10f;
    public float lungeCooldown = 1.6f;

    [Header("Combat & Knockback")]
    public int contactDamage = 1;
    public Vector2 damageHitboxSize = new Vector2(1.4f, 1.1f);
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
    private PlayerHealth playerHealth;
    private bool wasGrounded;
    private float fallPushTimer;
    private float fallDirectionX;
    private float currentDirectionX = 1f;
    private float turnaroundTimer;
    private float lungeTimer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyHealth = GetComponent<EnemyHealth>();

        // BioProbes float, everything else uses normal gravity
        rb.gravityScale = enemyType == LabEnemyType.BioProbe ? 0f : gravity;
        rb.freezeRotation = true;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            playerHealth = playerObj.GetComponent<PlayerHealth>();

            // Ignore solid collisions with the player so enemies don't push them around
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

        // Check contact damage every physics tick even if stationary or stunned
        CheckPlayerContactDamage();

        // Don't overwrite knockback velocity while stunned
        if (enemyHealth != null && enemyHealth.IsKnockedBack) return;

        // Use groundCheck or a downward raycast (never velocity.y == 0, which triggers at the peak of a jump!)
        bool isGrounded = groundCheck != null
            ? Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer)
            : CheckRayForGround(transform.position, Vector2.down, 0.6f);

        float horizontalDelta = player.position.x - transform.position.x;
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        // Raycast near the lower body so elevated platforms above don't block walking underneath
        Vector2 wallOrigin = (Vector2)transform.position + Vector2.down * 0.2f;
        bool isWallBlocked = CheckRayForGround(wallOrigin, Vector2.right * currentDirectionX, wallCheckDistance);

        switch (enemyType)
        {
            case LabEnemyType.SecurityDrone:
                HandleSecurityDrone(isGrounded, isWallBlocked);
                break;

            case LabEnemyType.MutatedSpecimen:
                HandleMutatedSpecimen(isGrounded, horizontalDelta, distanceToPlayer);
                break;

            case LabEnemyType.BioProbe:
                HandleBioProbe(horizontalDelta, distanceToPlayer);
                break;

            case LabEnemyType.TestSubject:
            default:
                HandleTestSubject(isGrounded, horizontalDelta, distanceToPlayer, isWallBlocked);
                break;
        }
    }

    // Chases the player along the ground when in range
    private void HandleTestSubject(bool isGrounded, float horizontalDelta, float distanceToPlayer, bool isWallBlocked)
    {
        // Small forward nudge off ledges so the collider doesn't get stuck on corners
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

        UpdateFacingWithDelay(horizontalDelta);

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

    // Patrols back and forth, turning around at walls and platform edges
    private void HandleSecurityDrone(bool isGrounded, bool isWallBlocked)
    {
        bool isAtLedge = false;
        if (isGrounded && ledgeCheck != null)
        {
            isAtLedge = !CheckRayForGround(ledgeCheck.position, Vector2.down, ledgeCheckDistance);
        }

        if (isWallBlocked || isAtLedge)
        {
            currentDirectionX *= -1f;
        }

        transform.localScale = new Vector3(currentDirectionX, 1f, 1f);
        rb.linearVelocity = new Vector2(currentDirectionX * speed, rb.linearVelocity.y);
    }

    // Waits on the ground and leaps toward the player on a cooldown
    private void HandleMutatedSpecimen(bool isGrounded, float horizontalDelta, float distanceToPlayer)
    {
        lungeTimer -= Time.fixedDeltaTime;

        // Only stop horizontal sliding after actually landing (never while rising or at the peak)
        if (isGrounded && rb.linearVelocity.y <= 0.05f && lungeTimer < lungeCooldown - 0.25f)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

            if (distanceToPlayer < chaseRange && lungeTimer <= 0f)
            {
                currentDirectionX = Mathf.Sign(horizontalDelta);
                if (currentDirectionX == 0f) currentDirectionX = 1f;

                transform.localScale = new Vector3(currentDirectionX, 1f, 1f);

                // Scale horizontal jump speed based on distance so close hops don't overshoot
                float scaledForceX = Mathf.Clamp(Mathf.Abs(horizontalDelta) * 1.5f, 3f, lungeForceX);
                rb.linearVelocity = new Vector2(currentDirectionX * scaledForceX, lungeForceY);
                lungeTimer = lungeCooldown;
            }
        }
    }


    // Floats through the air directly toward the player
    private void HandleBioProbe(float horizontalDelta, float distanceToPlayer)
    {
        UpdateFacingWithDelay(horizontalDelta);

        if (distanceToPlayer < chaseRange)
        {
            transform.localScale = new Vector3(currentDirectionX, 1f, 1f);
            Vector2 direction = (player.position - transform.position).normalized;
            rb.linearVelocity = direction * speed;
        }
        else
        {
            rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, Vector2.zero, 5f * Time.fixedDeltaTime);
        }
    }
    // Adds a short delay before flipping so the sprite doesn't jitter when overlapping the player
    private void UpdateFacingWithDelay(float horizontalDelta)
    {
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
    }

    // Raycasts for ground/walls while ignoring this enemy's own colliders
    private bool CheckRayForGround(Vector2 origin, Vector2 direction, float distance)
    {
        RaycastHit2D[] hits = Physics2D.RaycastAll(origin, direction, distance, groundLayer);
        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider != null && !hit.collider.isTrigger && !hit.collider.transform.IsChildOf(transform))
            {
                return true;
            }
        }
        return false;
    }

    // Directly checks hitbox overlap every physics step so stationary collisions never get skipped
    private void CheckPlayerContactDamage()
    {
        if (playerHealth == null || playerHealth.IsInvincible || playerHealth.IsDead) return;

        Collider2D[] hits = Physics2D.OverlapBoxAll(transform.position, damageHitboxSize, 0f);
        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                float knockbackDir = Mathf.Sign(player.position.x - transform.position.x);
                if (knockbackDir == 0f) knockbackDir = currentDirectionX;

                Vector2 knockbackVelocity = new Vector2(knockbackDir * knockbackForceX, knockbackForceY);
                playerHealth.TakeDamage(contactDamage, knockbackVelocity, gameObject.name);
                return;
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseRange);

        Gizmos.color = new Color(1f, 0.5f, 0f);
        Gizmos.DrawWireCube(transform.position, damageHitboxSize);

        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }

        Gizmos.color = Color.red;
        Vector3 wallOrigin = transform.position + Vector3.down * 0.2f;
        Gizmos.DrawLine(
            wallOrigin,
            wallOrigin + Vector3.right * currentDirectionX * wallCheckDistance
        );

        if (ledgeCheck != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(
                ledgeCheck.position,
                ledgeCheck.position + Vector3.down * ledgeCheckDistance
            );
        }
    }
}
