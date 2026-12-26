using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    public Transform attackPoint;
    public float attackCooldown = 0.4f;
    public float attackRange = 0.5f;
    public int attackDamage = 1;
    public float pogoBounceForce = 12f;
    public LayerMask enemyLayers;

    private float facingDirection = 1f;
    private float aimDirection = 0f;
    private float nextAttackTime;

    private PlayerHealth playerHealth;
    private Rigidbody2D rigidBody;

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();
        rigidBody = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (PauseMenu.IsGamePaused || DialogueManager.IsTalking) return;
        if (playerHealth != null && playerHealth.IsDead) return;

        // Track horizontal facing direction (remembers last pressed direction)
        if (Input.GetKey(KeyCode.RightArrow)) facingDirection = 1f;
        if (Input.GetKey(KeyCode.LeftArrow)) facingDirection = -1f;

        // Reset vertical aim each frame so releasing Up/Down returns to horizontal slashes
        aimDirection = 0f;
        if (Input.GetKey(KeyCode.UpArrow)) aimDirection = 1f;
        if (Input.GetKey(KeyCode.DownArrow)) aimDirection = -1f;

        if (aimDirection == 0f)
            attackPoint.localPosition = new Vector3(facingDirection * 0.8f, 0f, 0f);
        else
            attackPoint.localPosition = new Vector3(0f, aimDirection * 1.2f, 0f);

        if (Input.GetKeyDown(KeyCode.X) && Time.time >= nextAttackTime)
        {
            Attack();
        }
    }

    private void Attack()
    {
        nextAttackTime = Time.time + attackCooldown;
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

        // Prevent multiple pogo bounces if a single downward swing hits multiple enemies
        bool hasBounced = false;

        foreach (Collider2D enemyCollider in hitEnemies)
        {
            if (enemyCollider.isTrigger) continue;

            EnemyHealth health = enemyCollider.GetComponent<EnemyHealth>();
            if (health != null)
            {
                if (aimDirection == -1f && !hasBounced)
                {
                    rigidBody.linearVelocity = new Vector2(rigidBody.linearVelocity.x, pogoBounceForce);
                    hasBounced = true;
                }

                health.TakeDamage(attackDamage, transform.position);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
