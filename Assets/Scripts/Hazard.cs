using UnityEngine;

public class Hazard : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private bool useWaypoints = true;

    [Header("Waypoint Settings")]
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private float waypointReachDistance = 0.2f;
    private int currentWaypointIndex = 0;

    [Header("Bounce Settings")]
    [SerializeField] private float bounceForce = 5f;

    private Rigidbody2D rb;
    private Vector2 moveDirection;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        if (rb != null)
        {
            rb.gravityScale = 0f;
        }

        // If not using waypoints, set a random direction
        if (!useWaypoints || waypoints == null || waypoints.Length == 0)
        {
            useWaypoints = false;
            moveDirection = Random.insideUnitCircle.normalized;
            rb.velocity = moveDirection * moveSpeed;
        }
    }

    private void FixedUpdate()
    {
        if (useWaypoints && waypoints != null && waypoints.Length > 0)
        {
            MoveTowardsWaypoint();
        }
        else
        {
            // Bounce mode - velocity is set on collision
            // Just maintain speed
            if (rb.velocity.magnitude < moveSpeed * 0.5f)
            {
                rb.velocity = moveDirection * moveSpeed;
            }
        }
    }

    private void MoveTowardsWaypoint()
    {
        if (currentWaypointIndex >= waypoints.Length)
        {
            currentWaypointIndex = 0;
        }

        Transform targetWaypoint = waypoints[currentWaypointIndex];
        Vector2 direction = ((Vector2)targetWaypoint.position - rb.position).normalized;
        
        rb.velocity = direction * moveSpeed;

        // Check if reached waypoint
        float distance = Vector2.Distance(rb.position, targetWaypoint.position);
        if (distance < waypointReachDistance)
        {
            currentWaypointIndex++;
            if (currentWaypointIndex >= waypoints.Length)
            {
                currentWaypointIndex = 0;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Bounce off walls if in bounce mode
        if (!useWaypoints && collision.gameObject.CompareTag("Wall"))
        {
            Vector2 normal = collision.contacts[0].normal;
            moveDirection = Vector2.Reflect(moveDirection, normal);
            rb.velocity = moveDirection * moveSpeed;
        }
    }

    public void SetMoveSpeed(float newSpeed)
    {
        moveSpeed = newSpeed;
    }
}

