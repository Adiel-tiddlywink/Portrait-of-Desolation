using UnityEngine;

// Handles horizontal movement, jumping, coyote time, jump buffering, and ground detection
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement & Jump")]
    public float speed = 9f;
    public float jumpForce = 14f;
    public float coyoteTime = 0.07f;
    public float jumpBufferTime = 0.08f;
    public float maxFallSpeed = -25f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public Vector2 groundBoxSize = new Vector2(0.55f, 0.1f);
    public LayerMask groundLayer;

    [HideInInspector] public float facingDirection = 1f;
    [HideInInspector] public float moveInput;
    [HideInInspector] public float moveLockTimer;

    public bool IsGrounded => boxGrounded || collisionGrounded;

    private Rigidbody2D rigidBody;
    private PlayerHealth playerHealth;
    private PlayerAbilities abilities;

    private bool boxGrounded;
    private bool collisionGrounded;
    private float coyoteTimer;
    private float jumpBufferTimer;
    private bool isJumpReleased;
    private bool isFastFalling;

    private void Awake()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        playerHealth = GetComponent<PlayerHealth>();
        abilities = GetComponent<PlayerAbilities>();
    }

    private void Update()
    {
        // Ignore input while paused
        if (PauseMenu.IsGamePaused)
        {
            jumpBufferTimer = 0f;
            return;
        }

        // Stop movement input while dead or in dialogue
        if ((playerHealth != null && playerHealth.IsDead) || DialogueManager.IsTalking)
        {
            moveInput = 0f;
            jumpBufferTimer = 0f;
            isFastFalling = false;
            return;
        }

        // Read horizontal input
        moveInput = 0f;
        if (Input.GetKey(KeyCode.RightArrow)) moveInput += 1f;
        if (Input.GetKey(KeyCode.LeftArrow)) moveInput -= 1f;

        // Update facing direction unless locked by an ability
        bool isDashing = abilities != null && abilities.IsDashing;
        if (moveInput != 0f && moveLockTimer <= 0f && !isDashing)
        {
            facingDirection = Mathf.Sign(moveInput);
        }

        // Buffer jump press
        if (Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.Space))
            jumpBufferTimer = jumpBufferTime;
        else
            jumpBufferTimer -= Time.deltaTime;

        // Track early jump release for variable jump height
        if ((Input.GetKeyUp(KeyCode.Z) || Input.GetKeyUp(KeyCode.Space)) && rigidBody.linearVelocity.y > 0f)
            isJumpReleased = true;

        isFastFalling = Input.GetKey(KeyCode.DownArrow);
    }

    private void FixedUpdate()
    {
        if (PauseMenu.IsGamePaused) return;

        if (playerHealth != null && playerHealth.IsDead)
        {
            rigidBody.linearVelocity = Vector2.zero;
            return;
        }

        if (DialogueManager.IsTalking)
        {
            rigidBody.linearVelocity = new Vector2(0f, rigidBody.linearVelocity.y);
            return;
        }

        // Let knockback velocity play out uninterrupted
        if (playerHealth != null && playerHealth.IsKnockedBack)
        {
            rigidBody.gravityScale = rigidBody.linearVelocity.y < 0f ? 5f : 3f;
            return;
        }

        // Check ground overlap box
        if (groundCheck != null)
        {
            boxGrounded = Physics2D.OverlapBox(groundCheck.position, groundBoxSize, 0f, groundLayer);
        }

        // Yield physics control if dashing or wall-sliding
        if (abilities != null && abilities.HandleAbilitiesFixedUpdate(IsGrounded, moveInput, ref jumpBufferTimer, ref isJumpReleased))
        {
            return;
        }

        if (moveLockTimer > 0f)
            moveLockTimer -= Time.fixedDeltaTime;

        // Update coyote time
        if (IsGrounded)
            coyoteTimer = coyoteTime;
        else
            coyoteTimer -= Time.fixedDeltaTime;

        // Apply horizontal movement
        float velocityX = rigidBody.linearVelocity.x;
        if (moveLockTimer <= 0f)
        {
            velocityX = Mathf.MoveTowards(velocityX, moveInput * speed, 90f * Time.fixedDeltaTime);
        }

        float velocityY = rigidBody.linearVelocity.y;

        // Execute buffered jump
        if (jumpBufferTimer > 0f && coyoteTimer > 0f)
        {
            velocityY = jumpForce;
            coyoteTimer = 0f;
            jumpBufferTimer = 0f;
            isJumpReleased = false;
        }

        // Cut upward velocity on early release
        if (isJumpReleased)
        {
            if (velocityY > 0f) velocityY *= 0.5f;
            isJumpReleased = false;
        }

        // Apply fast-fall and clamp terminal velocity
        if (isFastFalling && velocityY < 0f) velocityY *= 1.04f;
        velocityY = Mathf.Max(velocityY, maxFallSpeed);

        // Increase gravity when falling
        rigidBody.gravityScale = velocityY < 0f ? 5f : 3f;
        rigidBody.linearVelocity = new Vector2(velocityX, velocityY);
    }

    // Refreshes air-dash availability when pogo-bouncing off enemies
    public void ResetAirDash()
    {
        if (abilities != null) abilities.ResetAirDash();
    }

    // Detects floor contacts alongside groundCheck so landings never miss
    private void OnCollisionStay2D(Collision2D collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f)
            {
                collisionGrounded = true;
                return;
            }
        }
        collisionGrounded = false;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        collisionGrounded = false;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(groundCheck.position, groundBoxSize);
    }
}
