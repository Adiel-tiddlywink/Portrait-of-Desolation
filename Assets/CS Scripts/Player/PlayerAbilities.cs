using FMODUnity;
using UnityEngine;

// Manages unlockable traversal abilities and syncs with SaveManager
public class PlayerAbilities : MonoBehaviour
{
    [Header("Dash")]
    public float dashSpeed = 22f;
    public float dashDuration = 0.16f;
    public float dashCooldown = 0.35f;
    public EventReference dashSound;

    [Header("Double Jump")]
    public float doubleJumpForce = 13f;
    public EventReference doubleJumpSound;

    [Header("Wall Slide & Wall Jump")]
    public LayerMask wallLayer;
    public Vector2 wallCheckOffset = new Vector2(0.55f, 0f);
    public float wallCheckRadius = 0.15f;
    public float wallSlideSpeed = 2.8f;
    public Vector2 wallJumpForce = new Vector2(11f, 14f);
    public float wallJumpLockTime = 0.14f;
    public float wallCoyoteTime = 0.1f;

    [Header("Ability Unlocks")]
    [SerializeField] private bool dashUnlocked = false;
    [SerializeField] private bool wallJumpUnlocked = false;
    [SerializeField] private bool doubleJumpUnlocked = false;

    public bool HasDash => (SaveManager.Instance != null && SaveManager.Instance.data.hasDash) || dashUnlocked;
    public bool HasWallJump => (SaveManager.Instance != null && SaveManager.Instance.data.hasWallJump) || wallJumpUnlocked;
    public bool HasDoubleJump => (SaveManager.Instance != null && SaveManager.Instance.data.hasDoubleJump) || doubleJumpUnlocked;
    public bool IsDashing => dashTimer > 0f;
    public bool IsWallSliding { get; private set; }

    private Rigidbody2D rigidBody;
    private PlayerMovement movement;
    private PlayerHealth playerHealth;

    private float dashTimer;
    private float dashCooldownTimer;
    private float dashDirection;
    private bool canAirDash = true;
    private bool canDoubleJump = true;

    private int wallDirection;
    private float wallCoyoteTimer;
    private int lastWallDirection;

    private void Awake()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        movement = GetComponent<PlayerMovement>();
        playerHealth = GetComponent<PlayerHealth>();
    }

    private void Update()
    {
        if (PauseMenu.IsGamePaused || DialogueManager.IsTalking) return;
        if (playerHealth != null && playerHealth.IsDead) return;

        if (dashCooldownTimer > 0f)
            dashCooldownTimer -= Time.deltaTime;

        // Trigger dash on C key
        if (HasDash && Input.GetKeyDown(KeyCode.C) && !IsDashing && dashCooldownTimer <= 0f)
        {
            if (movement.IsGrounded || canAirDash)
            {
                StartDash();
            }
        }

        // Trigger mid-air double jump on Z or Space when airborne and not wall-sliding
        if (HasDoubleJump && !movement.IsGrounded && !IsWallSliding && !IsDashing && canDoubleJump && wallCoyoteTimer <= 0f)
        {
            if (Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.Space))
            {
                PerformDoubleJump();
            }
        }
    }

    // Updates dash and wall physics; returns true when overriding standard movement
    public bool HandleAbilitiesFixedUpdate(bool isGrounded, float moveInput, ref float jumpBufferTimer, ref bool isJumpReleased)
    {
        // Cancel dash if player takes knockback
        if (playerHealth != null && playerHealth.IsKnockedBack)
        {
            dashTimer = 0f;
            return false;
        }

        CheckWalls();

        // Execute horizontal dash and cancel early on wall impact
        if (IsDashing)
        {
            if (wallDirection != 0 && wallDirection == Mathf.Sign(dashDirection))
            {
                dashTimer = 0f;
                rigidBody.linearVelocity = Vector2.zero;
                return false;
            }

            dashTimer -= Time.fixedDeltaTime;
            rigidBody.gravityScale = 0f;
            rigidBody.linearVelocity = new Vector2(dashDirection * dashSpeed, 0f);
            return true;
        }

        // Refresh mid-air abilities on ground contact
        if (isGrounded)
        {
            canAirDash = true;
            canDoubleJump = true;
        }

        // Check wall-slide conditions
        IsWallSliding = HasWallJump
            && !isGrounded
            && wallDirection != 0
            && Mathf.Sign(moveInput) == wallDirection
            && moveInput != 0f
            && rigidBody.linearVelocity.y < 0f;

        if (IsWallSliding)
        {
            wallCoyoteTimer = wallCoyoteTime;
            lastWallDirection = wallDirection;
            canAirDash = true;
            canDoubleJump = true;
        }
        else if (HasWallJump && !isGrounded && wallDirection != 0)
        {
            wallCoyoteTimer = wallCoyoteTime;
            lastWallDirection = wallDirection;
        }
        else
        {
            wallCoyoteTimer -= Time.fixedDeltaTime;
        }

        // Execute wall jump
        if (HasWallJump && jumpBufferTimer > 0f && !isGrounded && wallCoyoteTimer > 0f)
        {
            int jumpAwayDir = -lastWallDirection;
            rigidBody.linearVelocity = new Vector2(jumpAwayDir * wallJumpForce.x, wallJumpForce.y);
            movement.facingDirection = jumpAwayDir;
            movement.moveLockTimer = wallJumpLockTime;

            wallCoyoteTimer = 0f;
            jumpBufferTimer = 0f;
            isJumpReleased = false;
            IsWallSliding = false;
            return true;
        }

        // Clamp fall speed while wall sliding
        if (IsWallSliding)
        {
            float velocityX = Mathf.MoveTowards(rigidBody.linearVelocity.x, moveInput * movement.speed, 90f * Time.fixedDeltaTime);
            float velocityY = Mathf.Max(rigidBody.linearVelocity.y, -wallSlideSpeed);
            rigidBody.gravityScale = 1.5f;
            rigidBody.linearVelocity = new Vector2(velocityX, velocityY);
            return true;
        }

        return false;
    }

    private void StartDash()
    {
        dashDirection = (IsWallSliding && wallDirection != 0) ? -wallDirection : movement.facingDirection;
        movement.facingDirection = dashDirection;

        dashTimer = dashDuration;
        dashCooldownTimer = dashCooldown;

        if (!movement.IsGrounded)
            canAirDash = false;

        if (!dashSound.IsNull)
            RuntimeManager.PlayOneShot(dashSound, transform.position);
    }

    private void PerformDoubleJump()
    {
        canDoubleJump = false;
        rigidBody.linearVelocity = new Vector2(rigidBody.linearVelocity.x, doubleJumpForce);

        if (!doubleJumpSound.IsNull)
            RuntimeManager.PlayOneShot(doubleJumpSound, transform.position);
    }

    // Restores air dash and double jump when pogo-bouncing off enemies
    public void ResetAirDash()
    {
        canAirDash = true;
        canDoubleJump = true;
    }

    public void UnlockDash()
    {
        dashUnlocked = true;
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.data.hasDash = true;
            SaveManager.Instance.SaveGame();
        }
    }

    public void UnlockWallJump()
    {
        wallJumpUnlocked = true;
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.data.hasWallJump = true;
            SaveManager.Instance.SaveGame();
        }
    }

    public void UnlockDoubleJump()
    {
        doubleJumpUnlocked = true;
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.data.hasDoubleJump = true;
            SaveManager.Instance.SaveGame();
        }
    }

    private void CheckWalls()
    {
        Collider2D[] rightHits = Physics2D.OverlapCircleAll(
            (Vector2)transform.position + new Vector2(Mathf.Abs(wallCheckOffset.x), wallCheckOffset.y),
            wallCheckRadius,
            wallLayer
        );
        Collider2D[] leftHits = Physics2D.OverlapCircleAll(
            (Vector2)transform.position + new Vector2(-Mathf.Abs(wallCheckOffset.x), wallCheckOffset.y),
            wallCheckRadius,
            wallLayer
        );

        bool onRightWall = System.Array.Exists(rightHits, c => !c.isTrigger && !c.transform.IsChildOf(transform));
        bool onLeftWall = System.Array.Exists(leftHits, c => !c.isTrigger && !c.transform.IsChildOf(transform));

        if (onRightWall) wallDirection = 1;
        else if (onLeftWall) wallDirection = -1;
        else wallDirection = 0;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Vector2 leftOrigin = (Vector2)transform.position + new Vector2(-Mathf.Abs(wallCheckOffset.x), wallCheckOffset.y);
        Vector2 rightOrigin = (Vector2)transform.position + new Vector2(Mathf.Abs(wallCheckOffset.x), wallCheckOffset.y);
        Gizmos.DrawWireSphere(leftOrigin, wallCheckRadius);
        Gizmos.DrawWireSphere(rightOrigin, wallCheckRadius);
    }
}
