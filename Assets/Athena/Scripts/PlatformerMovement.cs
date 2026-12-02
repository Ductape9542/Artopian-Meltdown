using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlatformerMovement : MonoBehaviour
{
    [Header("Movement & Jump")]
    public float movespeed;
    public float jumpHight;
    public int maxJumps = 2; // 2 = normal jump + 1 double jump
    public float doubleJumpDelay = 0.25f; // Time before holding Space triggers the double jump
    public LayerMask groundLayer; // Set this to your Ground layer in the Inspector
    public Rigidbody2D rb2d;

    [Header("Knockback")]
    public Vector2 KBForce;
    public float KBCounter;
    public float KBTotalTime;
    public bool KnockFromRight;

    [HideInInspector] public bool canMove = true;
    [HideInInspector] public float platformVelocityX = 0f;

    private float _movement;
    private int jumpsRemaining;
    private bool isGrounded;
    private bool isJumpHeld;
    private float lastJumpTime;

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
            return;
        }
        _movement = ctx.ReadValue<Vector2>().x * movespeed;
    }

    public void Jump(InputAction.CallbackContext ctx)
    {
        if (ctx.started)
        {
            isJumpHeld = true;

            if (canMove && jumpsRemaining > 0)
            {
                PerformJump();
            }
        }
        else if (ctx.canceled)
        {
            isJumpHeld = false;
        }
    }

    private void PerformJump()
    {
        rb2d.linearVelocityY = jumpHight;
        jumpsRemaining--;
        isGrounded = false;
        platformVelocityX = 0f;
        lastJumpTime = Time.time;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckGroundCollision(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (rb2d.linearVelocityY <= 0.1f)
        {
            CheckGroundCollision(collision);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (((1 << collision.gameObject.layer) & groundLayer) != 0)
        {
            isGrounded = false;

            // If we walked off a ledge without jumping, consume the ground jump so only the double jump remains
            if (jumpsRemaining == maxJumps)
            {
                jumpsRemaining = maxJumps - 1;
            }
        }
    }

    private void CheckGroundCollision(Collision2D collision)
    {
        if (((1 << collision.gameObject.layer) & groundLayer) == 0) return;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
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

        // Continuous jump + double jump while Space is held
        if (isJumpHeld && jumpsRemaining > 0 && KBCounter <= 0)
        {
            if (isGrounded)
            {
                PerformJump();
            }
            else if (Time.time >= lastJumpTime + doubleJumpDelay)
            {
                PerformJump();
            }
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
        isJumpHeld = false;
        jumpsRemaining = isGrounded ? maxJumps : 0;

        if (rb2d != null)
        {
            rb2d.linearVelocity = Vector2.zero;
        }
    }

}
