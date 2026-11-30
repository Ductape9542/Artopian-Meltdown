using UnityEngine;
using UnityEngine.Events;


public class Lever : MonoBehaviour
{
    [Header("Interaction")]
    public KeyCode interactKey = KeyCode.E;
    public bool oneTimeUse = false;

    [Header("Events")]
    public UnityEvent onLeverActivated;

    private bool playerInRange = false;
    private bool hasBeenUsed = false;

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(interactKey))
        {
            if (oneTimeUse && hasBeenUsed) return;

            ActivateLever();
        }
    }

    private void ActivateLever()
    {
        hasBeenUsed = true;

    

         // Trigger whatever is hooked up in the Inspector
        onLeverActivated.Invoke();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }
}
