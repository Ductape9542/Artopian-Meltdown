using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [Header("Waypoints")]
    public Transform pointA;
    public Transform pointB;
    public float moveSpeed = 3f;

    private Rigidbody2D rb;
    private Vector2 targetPosition;
    private Vector2 platformVelocity;
    private PlatformerMovement currentPlayer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        targetPosition = pointB.position;
    }

    void FixedUpdate()
    {
        Vector2 oldPosition = rb.position;
        Vector2 newPosition = Vector2.MoveTowards(oldPosition, targetPosition, moveSpeed * Time.fixedDeltaTime);

        platformVelocity = (newPosition - oldPosition) / Time.fixedDeltaTime;
        rb.MovePosition(newPosition);

        // Continuously sync speed while player is on top
        if (currentPlayer != null)
        {
            currentPlayer.platformVelocityX = platformVelocity.x;
        }

        if (Vector2.Distance(rb.position, targetPosition) < 0.05f)
        {
            targetPosition = (targetPosition == (Vector2)pointB.position) ? pointA.position : pointB.position;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y < -0.5f)
                {
                    currentPlayer = collision.gameObject.GetComponent<PlatformerMovement>();
                    break;
                }
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && currentPlayer != null)
        {
            currentPlayer.platformVelocityX = 0f;
            currentPlayer = null;
        }
    }

    private void OnDisable()
    {
        // Safely reset player speed if the platform is ever deactivated while they are on it
        if (currentPlayer != null)
        {
            currentPlayer.platformVelocityX = 0f;
            currentPlayer = null;
        }
    }


}
