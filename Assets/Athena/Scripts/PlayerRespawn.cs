using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerRespawn : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHits = 3;
    public float hitCooldown = 0.5f; // Controls how fast consecutive hits register while touching a hazard
    private int currentHits = 0;
    private float lastHitTime = -10f;

    [Header("Respawn Settings")]
    public PlatformerMovement movementScript;
    [Header("Player Health")]
    public PlayerHealth playerHealth;

    private bool isRespawning = false;

    void Start()
    {
        if (movementScript == null)
        {
            movementScript = GetComponent<PlatformerMovement>();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckHazard(collision.gameObject);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        CheckHazard(collision.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        CheckHazard(collision.gameObject);
    }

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
        playerHealth.health = playerHealth.health - 1;
        Debug.Log("Player hit! Hits taken: " + currentHits + " / " + maxHits);

        if (currentHits >= maxHits)
        {
            isRespawning = true;
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
