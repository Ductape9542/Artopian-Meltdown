using UnityEngine;

public class Door : MonoBehaviour
{
    [Header("Movement Settings")]
    public Vector3 openOffset = new Vector3(0f, 3f, 0f); // Moves 3 units up when opened
    public float openSpeed = 5f;

    private Vector3 closedPosition;
    private Vector3 targetPosition;
    private bool isOpen = false;

    void Start()
    {
        closedPosition = transform.position;
        targetPosition = closedPosition;
    }

    void Update()
    {
        // Smoothly move the door toward its target position
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, openSpeed * Time.deltaTime);
    }

    public void ToggleDoor()
    {
        isOpen = !isOpen;
        targetPosition = isOpen ? closedPosition + openOffset : closedPosition;
    }

    public void OpenDoor()
    {
        isOpen = true;
        targetPosition = closedPosition + openOffset;
        SoundEffectManager.Play("Door");
    }

    [SerializeField] private Collider2D solidCollider;
    [SerializeField] private SpriteRenderer doorSprite;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            solidCollider.enabled = false;
            // Optional: fade or swap sprite to show it is open
            Color c = doorSprite.color;
            c.a = 0.3f;
            doorSprite.color = c;
        }
    }
}
