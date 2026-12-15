using UnityEngine;

public class MoveRight : MonoBehaviour
{
    // How fast the player walks.
    public float speed = 9f;

    // How hard the player jumps.
    public float jumpForce = 14f;

    // The player's physics body.
    Rigidbody2D rb;

    // True while the player is standing on something.
    bool grounded;

    // Find the Rigidbody2D once at the start.
    void Awake() => rb = GetComponent<Rigidbody2D>();

    void Update()
    {
        // Pick a walking speed based on the keys held.
        float moveX = 0f;
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) moveX = speed;
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) moveX = -speed;

        // Speed up and slow down smoothly instead of snapping.
        float x = Mathf.MoveTowards(rb.linearVelocity.x, moveX, 90f * Time.deltaTime);

        // Keep the current up and down speed.
        float y = rb.linearVelocity.y;

        // Jump, but only when standing on the ground.
        if ((Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Space)) && grounded) y = jumpForce;

        // Letting go of jump early cuts the jump short.
        if ((Input.GetKeyUp(KeyCode.UpArrow) || Input.GetKeyUp(KeyCode.W) || Input.GetKeyUp(KeyCode.Space)) && y > 0) y *= 0.5f;

        // Holding down while falling makes you fall faster.
        if ((Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S)) && y < 0) y *= 1.02f;

        // Fall faster than you rise, so jumps feel snappy.
        rb.gravityScale = y < 0 ? 5f : 3f;

        // Apply the final speed to the player.
        rb.linearVelocity = new Vector2(x, y);
    }

    // Standing on something that faces up counts as the ground.
    void OnCollisionStay2D(Collision2D c) => grounded = c.GetContact(0).normal.y > 0.5f;

    // Leaving whatever we touched means we are in the air.
    void OnCollisionExit2D(Collision2D c) => grounded = false;
}