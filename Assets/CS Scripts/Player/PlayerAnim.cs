using UnityEngine;

// Reads player movement and ability states to drive Ash's Animator parameters and sprite facing
public class PlayerAnim : MonoBehaviour
{
    private Animator anim;
    private PlayerMovement movement;
    private PlayerAbilities abilities;
    private Rigidbody2D rb;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        movement = GetComponentInParent<PlayerMovement>();
        abilities = GetComponentInParent<PlayerAbilities>();
        rb = GetComponentInParent<Rigidbody2D>();
    }

    private void Update()
    {
        if (anim == null || movement == null || rb == null) return;

        // Flip Visuals left or right using movement.facingDirection (1 or -1)
        transform.localScale = new Vector3(movement.facingDirection, 1f, 1f);

        // Send movement states to the Animator
        anim.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
        anim.SetBool("IsGrounded", movement.IsGrounded);
        anim.SetFloat("VerticalVelocity", rb.linearVelocity.y);

        // Send ability states to the Animator
        if (abilities != null)
        {
            anim.SetBool("IsDashing", abilities.IsDashing);
            anim.SetBool("IsWallSliding", abilities.IsWallSliding);
        }
    }
}
