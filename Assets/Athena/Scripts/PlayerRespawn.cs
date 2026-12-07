using System.Collections;
using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHits = 3;
    public float hitCooldown = 0.5f; // Controls how fast consecutive hits register while touching a hazard
    private int currentHits = 0;
    private float lastHitTime = -10f;

    [Header("Respawn Settings")]
    public Transform startPoint;
    public float respawnFreezeTime = 1.0f;
    public PlatformerMovement movementScript;

    private Vector3 initialPosition;
    private Quaternion initialRotation;
    private Vector3 initialScale;

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private bool isRespawning = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (movementScript == null)
        {
            movementScript = GetComponent<PlatformerMovement>();
        }

        if (startPoint != null)
        {
            initialPosition = new Vector3(startPoint.position.x, startPoint.position.y, transform.position.z);
            initialRotation = startPoint.rotation;
        }
        else
        {
            initialPosition = transform.position;
            initialRotation = transform.rotation;
        }
        initialScale = transform.localScale;
    }

    // 1. Triggers on the first frame of physical contact
    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckHazard(collision.gameObject);
    }

    // 2. Keeps checking while holding D / pressing against the hazard
    private void OnCollisionStay2D(Collision2D collision)
    {
        CheckHazard(collision.gameObject);
    }

    // 3. Triggers on the first frame of trigger contact
    private void OnTriggerEnter2D(Collider2D collision)
    {
        CheckHazard(collision.gameObject);
    }

    // 4. Keeps checking while holding D inside a trigger hazard
    private void OnTriggerStay2D(Collider2D collision)
    {
        CheckHazard(collision.gameObject);
    }

    private void CheckHazard(GameObject other)
    {
        if (other.CompareTag("Hazard")) 
        {
            TakeHit();
        }
    }

    public void TakeHit()
    {
        if (isRespawning) return;
        if (Time.time - lastHitTime < hitCooldown) return;

        lastHitTime = Time.time;
        currentHits++;
        Debug.Log("Player hit! Hits taken: " + currentHits + " / " + maxHits);

        if (currentHits >= maxHits)
        {
            StartCoroutine(RespawnRoutine());
        }
    }

    private IEnumerator RespawnRoutine()
    {
        isRespawning = true;

        // Teleport player back to the starting transform
        transform.position = initialPosition;
        transform.rotation = initialRotation;
        transform.localScale = initialScale;

        // Wipe knockback, stop velocity, and freeze physics
        if (movementScript != null)
        {
            movementScript.FreezeAndReset(true);
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.simulated = false;
        }

        // Reset sprite visibility, color, and animations
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
            spriteRenderer.color = Color.white;
        }

        if (anim != null)
        {
            anim.Rebind();
            anim.Update(0f);
        }

        // Stay completely still for 1 second
        yield return new WaitForSeconds(respawnFreezeTime);

        // Reset hit counter to 0 for the brand-new life
        currentHits = 0;

        // Re-enable physics and movement controls
        if (rb != null)
        {
            rb.simulated = true;
        }

        if (movementScript != null)
        {
            movementScript.FreezeAndReset(false);
        }

        Physics2D.SyncTransforms();
        isRespawning = false;
    }
}
