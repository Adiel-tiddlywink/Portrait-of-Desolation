using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement & Jump")]
    public float speed = 9f;
    public float jumpForce = 14f;
    public float coyoteTime = 0.07f;
    public float jumpBufferTime = 0.08f;

    private Rigidbody2D rigidBody;
    private PlayerHealth playerHealth;
    private bool isGrounded;
    private float coyoteTimer;
    private float jumpBufferTimer;
    private float moveInput;
    private bool isJumpReleased;
    private bool isFastFalling;

    private void Awake()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        playerHealth = GetComponent<PlayerHealth>();
    }

    private void Update()
    {
        if (PauseMenu.IsGamePaused) return;

        if ((playerHealth != null && playerHealth.IsDead) || DialogueManager.IsTalking)
        {
            moveInput = 0f;
            jumpBufferTimer = 0f;
            isFastFalling = false;
            return;
        }

        // Holding both Left and Right cancels out to 0
        moveInput = 0f;
        if (Input.GetKey(KeyCode.RightArrow)) moveInput += 1f;
        if (Input.GetKey(KeyCode.LeftArrow)) moveInput -= 1f;

        if (Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.Space))
            jumpBufferTimer = jumpBufferTime;
        else
            jumpBufferTimer -= Time.deltaTime;

        if (Input.GetKeyUp(KeyCode.Z) || Input.GetKeyUp(KeyCode.Space))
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

        if (playerHealth != null && playerHealth.IsKnockedBack)
        {
            rigidBody.gravityScale = rigidBody.linearVelocity.y < 0f ? 5f : 3f;
            return;
        }

        if (isGrounded) coyoteTimer = coyoteTime;
        else coyoteTimer -= Time.fixedDeltaTime;

        float velocityX = Mathf.MoveTowards(rigidBody.linearVelocity.x, moveInput * speed, 90f * Time.fixedDeltaTime);
        float velocityY = rigidBody.linearVelocity.y;

        if (jumpBufferTimer > 0f && coyoteTimer > 0f)
        {
            velocityY = jumpForce;
            coyoteTimer = 0f;
            jumpBufferTimer = 0f;
            isJumpReleased = false;
        }

        // Cut upward velocity early when the jump button is released for variable jump height
        if (isJumpReleased)
        {
            if (velocityY > 0f) velocityY *= 0.5f;
            isJumpReleased = false;
        }

        if (isFastFalling && velocityY < 0f) velocityY *= 1.04f;

        // Increase gravity when falling for snappier platforming
        rigidBody.gravityScale = velocityY < 0f ? 5f : 3f;
        rigidBody.linearVelocity = new Vector2(velocityX, velocityY);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f)
            {
                isGrounded = true;
                return;
            }
        }
        isGrounded = false;
    }

    private void OnCollisionExit2D(Collision2D collision) => isGrounded = false;
}
