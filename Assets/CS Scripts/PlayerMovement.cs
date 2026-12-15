using UnityEngine;

public class MoveRight : MonoBehaviour
{
    public float speed = 9f;
    public float jumpForce = 14f;
    Rigidbody2D rb;
    bool grounded;
    void Awake() => rb = GetComponent<Rigidbody2D>();

    void Update()
    {
        float moveX = 0f;
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) moveX = speed;
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) moveX = -speed;
        float x = Mathf.MoveTowards(rb.linearVelocity.x, moveX, 90f * Time.deltaTime);
        float y = rb.linearVelocity.y;

        if ((Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Space)) && grounded) y = jumpForce;
        if ((Input.GetKeyUp(KeyCode.UpArrow) || Input.GetKeyUp(KeyCode.W) || Input.GetKeyUp(KeyCode.Space)) && y > 0) y *= 0.5f;
        if ((Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S)) && y < 0) y *= 1.02f;

        rb.gravityScale = y < 0 ? 5f : 3f;
        rb.linearVelocity = new Vector2(x, y);
    }

    void OnCollisionStay2D(Collision2D c) => grounded = c.GetContact(0).normal.y > 0.5f;
    void OnCollisionExit2D(Collision2D c) => grounded = false;
}