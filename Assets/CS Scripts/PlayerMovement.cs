using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // How fast the player walks, in units per second.
    public float speed = 9f;

    // How fast the player shoots upward when jumping, in units per second.
    // Jump height is about (speed x speed) / (2 x gravity).
    // Here: 14 x 14 / (2 x 29.4) = about 3.3 units high.
    // (Gravity is 9.81 x the gravity scale of 3 = 29.4.)
    public float jumpForce = 14f;

    Rigidbody2D rb;
    PlayerHealth playerHealth;
    bool grounded;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerHealth = GetComponent<PlayerHealth>();
    }

    void Update()
    {
        // While the pause menu is open, ignore movement and jump inputs.
        if (PauseMenu.GameIsPaused) return;

        // While dead, keep the player completely still until respawning.
        if (playerHealth != null && playerHealth.IsDead)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // While someone is talking, stop walking but let gravity keep working.
        // Setting x to 0 stops sideways movement. Keeping the current y speed
        // means the player still falls if they are in the air.
        // "return" ends Update here, so the movement code below is skipped.
        if (DialogueManager.IsTalking)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            return;
        }

        // While knocked back, let the knockback velocity play out without player input overwriting it.
        if (playerHealth != null && playerHealth.IsKnockedBack)
        {
            rb.gravityScale = rb.linearVelocity.y < 0 ? 5f : 3f;
            return;
        }

        // Pick a target speed. Right is positive, left is negative.
        float moveX = 0f;
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) moveX = speed;
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) moveX = -speed;

        // MoveTowards steps the current speed toward the target, never past it.
        // 90 x Time.deltaTime = 90 speed per second, so going from 0 to 9
        // takes about 0.1 seconds. Time.deltaTime keeps it the same on any frame rate.
        float x = Mathf.MoveTowards(rb.linearVelocity.x, moveX, 90f * Time.deltaTime);

        // Up and down speed. Positive is up, negative is down.
        float y = rb.linearVelocity.y;

        // Jump: set the upward speed to jumpForce, only on the ground.
        if ((Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Space)) && grounded) y = jumpForce;

        // Let go early while rising: multiply by 0.5 to halve the upward speed.
        // The jump ends sooner, so you get a shorter hop.
        if ((Input.GetKeyUp(KeyCode.UpArrow) || Input.GetKeyUp(KeyCode.W) || Input.GetKeyUp(KeyCode.Space)) && y > 0) y *= 0.5f;

        // While falling, y is negative. Multiplying by 1.02 makes it 2% more
        // negative each frame, so you fall faster the longer you hold down.
        // (It happens every frame, so it grows quickly: about 3x per second at 60 fps.)
        if ((Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S)) && y < 0) y *= 1.02f;

        // Gravity strength = Unity's gravity (9.81) x the gravity scale.
        // Falling: 9.81 x 5 = about 49. Rising: 9.81 x 3 = about 29.
        // Stronger gravity on the way down makes the jump feel snappy.
        rb.gravityScale = y < 0 ? 5f : 3f;

        // Combine sideways and up/down speed into one direction and apply it.
        rb.linearVelocity = new Vector2(x, y);
    }

    // A contact "normal" is an arrow of length 1 pointing away from the surface.
    // Its y part is 1 for a flat floor, 0 for a wall, and -1 for a ceiling.
    // Above 0.5 means the surface is tilted less than 60 degrees, so it counts as ground.
    void OnCollisionStay2D(Collision2D c) => grounded = c.GetContact(0).normal.y > 0.5f;

    void OnCollisionExit2D(Collision2D c) => grounded = false;
}
