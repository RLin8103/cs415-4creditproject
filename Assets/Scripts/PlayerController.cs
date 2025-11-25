using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float maxSpeed = 7f;
    [SerializeField] private float drag = 0.9f;

    [Header("Visual Feedback")]
    [SerializeField] private float hitFlashDuration = 0.2f;
    [SerializeField] private Color hitFlashColor = Color.red;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private float hitFlashTimer = 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    private void Start()
    {
        // Set up Rigidbody2D properties for arcade feel
        if (rb != null)
        {
            rb.gravityScale = 0f; // No gravity in top-down
            rb.drag = drag;
        }
    }

    private void Update()
    {
        // Handle hit flash
        if (hitFlashTimer > 0f)
        {
            hitFlashTimer -= Time.deltaTime;
            if (hitFlashTimer <= 0f && spriteRenderer != null)
            {
                spriteRenderer.color = originalColor;
            }
        }
    }

    private void FixedUpdate()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        // Get input from WASD or Arrow keys
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        float verticalInput = Input.GetAxisRaw("Vertical");

        Vector2 movement = new Vector2(horizontalInput, verticalInput).normalized;

        // Apply force-based movement
        if (movement.magnitude > 0f)
        {
            rb.AddForce(movement * moveSpeed);
        }

        // Clamp velocity to max speed
        if (rb.velocity.magnitude > maxSpeed)
        {
            rb.velocity = rb.velocity.normalized * maxSpeed;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Handle collecting orbs
        if (other.CompareTag("EnergyOrb"))
        {
            GameManager.Instance.CollectOrb();
            Destroy(other.gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Handle hazard collision
        if (collision.gameObject.CompareTag("Hazard"))
        {
            GameManager.Instance.HitByHazard();
            TriggerHitFlash();
        }
    }

    public void TriggerHitFlash()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = hitFlashColor;
            hitFlashTimer = hitFlashDuration;
        }
    }
}

