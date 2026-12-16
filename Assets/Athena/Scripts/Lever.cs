using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;


public class Lever : MonoBehaviour
{

    [Header("Interaction")]
    public bool oneTimeUse = false;

    [Header("Events")]
    public UnityEvent onLeverActivated;

    private bool playerInRange = false;
    private bool hasBeenUsed = false;

    // Input Action for interaction
    private InputAction interactAction;

    private void Awake()
    {
        // Create an InputAction for "Interact"
        interactAction = new InputAction(
            type: InputActionType.Button,
            binding: "<Keyboard>/e" // Default binding to 'E'
        );

        // Subscribe to the performed event
        interactAction.performed += ctx =>
        {
            if (playerInRange)
            {
                if (oneTimeUse && hasBeenUsed)
                    return;

                ActivateLever();
            }
        };
    }

    private void OnEnable()
    {
        interactAction.Enable();
    }

    private void OnDisable()
    {
        interactAction.Disable();
    }

    private void ActivateLever()
    {
        hasBeenUsed = true;
        onLeverActivated.Invoke(); // Trigger UnityEvent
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

  
