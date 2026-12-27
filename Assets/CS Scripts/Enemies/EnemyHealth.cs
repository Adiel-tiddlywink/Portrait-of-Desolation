using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float knockbackDuration = 0.15f;
    float knockbackTimer;
    public bool IsKnockedBack => knockbackTimer > 0f;

    public int maxHealth = 3;
    public float knockbackForce = 6f;
    public float flashDuration = 0.1f;

    int currentHealth;
    Rigidbody2D rb;
    SpriteRenderer sr;
    Color originalColor;

    void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        if (sr != null) originalColor = sr.color;
    }

    public void TakeDamage(int damage, Vector2 attackerPosition)
    {
        knockbackTimer = knockbackDuration;
        currentHealth = currentHealth - damage;
        Debug.Log(gameObject.name + " took damage! Health left: " + currentHealth);

        if (rb != null)
        {
            float direction = Mathf.Sign(transform.position.x - attackerPosition.x);
            if (direction == 0f) direction = 1f;
            rb.linearVelocity = new Vector2(direction * knockbackForce, 0f);
        }

        if (sr != null)
        {
            CancelInvoke(nameof(ResetColor));
            sr.color = Color.white;
            Invoke(nameof(ResetColor), flashDuration);
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Update()
    {
        if (knockbackTimer > 0f)
            knockbackTimer -= Time.deltaTime;
    }

    void ResetColor()
    {
        if (sr != null) sr.color = originalColor;
    }

    void Die()
    {
        Debug.Log(gameObject.name + " died!");
        Destroy(gameObject);
    }
}
