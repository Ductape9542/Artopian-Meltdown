using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class PlatformerMovement : MonoBehaviour
{
    [SerializeField] private AudioClip jumpClip;
    [Header("Movement & Jump")]
    public float movespeed;
    public float jumpHight;
    public int maxJumps = 2; // 2 = normal jump + 1 double jump
    public Rigidbody2D rb2d;
    public Animator animator;
    public SpriteRenderer spriteRenderer;
    public UnityEngine.Transform transform;
    [SerializeField] private AudioClip jumpSoundClip;

    [Header("Knockback")]
    public Vector2 KBForce;
    public float KBCounter;
    public float KBTotalTime;
    public bool KnockFromRight;

    [HideInInspector] public bool canMove = true;
    [HideInInspector] public float platformVelocityX = 0f;

    private float _movement;

    private float xPosLastFrame;
    private int jumpsRemaining;
    [HideInInspector] public Vector3 direction;

    void Start()
    {
        if (rb2d == null) rb2d = GetComponent<Rigidbody2D>();

        rb2d.freezeRotation = true;
        rb2d.sleepMode = RigidbodySleepMode2D.NeverSleep;
        rb2d.interpolation = RigidbodyInterpolation2D.Interpolate;

        jumpsRemaining = maxJumps;
    }

    void Update()
    {
    
        if (KBCounter > 0)
        {
            KBCounter -= Time.deltaTime;
        }
    
    }
    public void Move(InputAction.CallbackContext ctx)
    {
        if (!canMove)
        {
            _movement = 0f;
            animator.SetBool("IsWalking", false);
            direction = Vector3.zero;
            return;
        }
        Vector2 input = ctx.ReadValue<Vector2>();
        _movement = input.x * movespeed;

        if (spriteRenderer != null)
        {
            if (input.x > 0.01f)
            {
                spriteRenderer.flipX = false;
            }
            else if (input.x < -0.01f)
            {
                spriteRenderer.flipX = true;
            }
        }
      

        // Updates direction whenever the player presses left/right (or use 'direction = input;' if you want 0 when stopped)
        if (input != Vector2.zero)
        {
            direction = new Vector3(input.x, input.y, 0f).normalized;
            animator.SetBool("IsWalking", true);
        }
        else
        {
            animator.SetBool("IsWalking", false);
        }
    }

    public void Jump(InputAction.CallbackContext ctx)
    {
        if (!canMove) return;

        // Activates immediately every time Space is pressed down, as long as jumps remain
        if (ctx.started && jumpsRemaining > 0)
        {
            if (rb2d == null) Debug.LogError("rb2d is null!", this);

            rb2d.linearVelocityY = jumpHight;
            jumpsRemaining--;
            platformVelocityX = 0f;
            animator.SetBool("IsGrounded", false);
            animator.SetTrigger("Jump");
            SoundEffectManager.Play("Jump");
        }
    }

    // Automatically reset jumps when landing on the top surface of any floor or platform
    private void OnCollisionEnter2D(Collision2D collision)
    {
        ResetJumpsOnGround(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (rb2d.linearVelocityY <= 0.1f)
        {
            ResetJumpsOnGround(collision);
            animator.SetBool("IsGrounded", true);
        }
    }

    private void ResetJumpsOnGround(Collision2D collision)
    {
        foreach (ContactPoint2D contact in collision.contacts)
        {
            // contact.normal.y > 0.5f means the surface is below the player's feet (not a wall or ceiling)
            if (contact.normal.y > 0.5f)
            {
                jumpsRemaining = maxJumps;
                break;
            }
        }
    }
    

    private void FixedUpdate()
    {
        if (!canMove)
        {
            rb2d.linearVelocity = new Vector2(platformVelocityX, rb2d.linearVelocityY);
            return;
        }

        if (KBCounter <= 0)
        {
            rb2d.linearVelocityX = _movement + platformVelocityX;
        }
        else
        {
            float weight = KBCounter / KBTotalTime;

            if (KnockFromRight == true)
            {
                rb2d.linearVelocityX = Mathf.Lerp(_movement, -KBForce.x, weight) + platformVelocityX;
                rb2d.linearVelocityY = Mathf.Lerp(-KBForce.y, KBForce.y, weight);
            }
            else
            {
                rb2d.linearVelocityX = Mathf.Lerp(_movement, KBForce.x, weight) + platformVelocityX;
                rb2d.linearVelocityY = Mathf.Lerp(-KBForce.y, KBForce.y, weight);
            }
        }
    }

    public void FreezeAndReset(bool freeze)
    {
        canMove = !freeze;
        KBCounter = 0f;
        _movement = 0f;
        platformVelocityX = 0f;
        jumpsRemaining = maxJumps;

        if (rb2d != null)
        {
            rb2d.linearVelocity = Vector2.zero;
        }
    }

}
