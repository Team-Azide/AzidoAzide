using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D rigidbody2d;

    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float runSpeedScale = 1.5f;

    [SerializeField] private float dashCooldown = 5f;
    [SerializeField] private float dashDistance = 5f;
    [SerializeField] private float dashSpeed = 19f;

    [SerializeField] private float jumpForce = 7f;

    private Collider2D bodyCollider;
    private readonly List<Collider2D> groundOverlapResults = new List<Collider2D>();
    private bool jumpRequested;
    private float horizontalInput;

    private int facingDirection = 1;

    private float dashCooldownRemaining;
    private bool isDashing;
    private float dashTargetAlongDirection;

    private bool isRunning;
    private bool isMovementLocked;

    public bool IsDashing => isDashing;

    void Awake()
    {
        if (rigidbody2d == null)
            rigidbody2d = GetComponent<Rigidbody2D>();

        bodyCollider = rigidbody2d.GetComponent<Collider2D>();
    }

    void Start()
    {
        horizontalInput = 0;
        isRunning = false;
    }

    void OnDisable()
    {
        horizontalInput = 0f;
        jumpRequested = false;
        if (isDashing)
            EndDash();

        rigidbody2d.linearVelocity = Vector2.zero;
    }

    void FixedUpdate()
    {
        float stepTime = Time.fixedDeltaTime;
        dashCooldownRemaining = Mathf.MoveTowards(dashCooldownRemaining, 0f, stepTime);

        if (isMovementLocked)
        {
            rigidbody2d.linearVelocityX = 0f;
            return;
        }

        if (isDashing)
        {
            const float dashEndTolerance = 0.0001f;
            float remainingDistance = dashTargetAlongDirection - rigidbody2d.position.x * facingDirection;
            if (remainingDistance > dashEndTolerance)
            {
                float stepSpeed = Mathf.Min(dashSpeed, remainingDistance / stepTime);
                rigidbody2d.linearVelocity = new Vector2(facingDirection * stepSpeed, 0f);
                return;
            }

            EndDash();
        }

        float xVelocity = horizontalInput * moveSpeed;
        if (isRunning)
            xVelocity *= runSpeedScale;

        rigidbody2d.linearVelocityX = xVelocity;

        if (!jumpRequested)
            return;

        jumpRequested = false;
        if (rigidbody2d.linearVelocityY <= 0f && IsGrounded())
            rigidbody2d.AddForceY(jumpForce, ForceMode2D.Impulse);
    }

    public void SetMovementLocked(bool locked)
    {
        isMovementLocked = locked;
        if (locked)
        {
            jumpRequested = false;
            rigidbody2d.linearVelocityX = 0f;
        }
    }

    public void SetMoveInput(float moveInput)
    {
        horizontalInput = moveInput;
        if (!isDashing && moveInput != 0f)
            facingDirection = moveInput > 0f ? 1 : -1;
    }

    public void RequestJump()
    {
        if (!isMovementLocked && !isDashing)
            jumpRequested = true;
    }

    private bool IsGrounded()
    {
        if (bodyCollider == null || !bodyCollider.enabled)
            return false;

        const float checkHeight = 0.1f;
        Bounds bounds = bodyCollider.bounds;
        Vector2 center = new Vector2(bounds.center.x, bounds.min.y);
        Vector2 size = new Vector2(bounds.size.x * 0.9f, checkHeight);
        ContactFilter2D filter = new ContactFilter2D { useTriggers = false };

        Physics2D.OverlapBox(center, size, 0f, filter, groundOverlapResults);
        foreach (Collider2D overlap in groundOverlapResults)
        {
            if (overlap.attachedRigidbody != rigidbody2d)
                return true;
        }

        return false;
    }

    public void RequestDash()
    {
        if (isMovementLocked || isDashing || dashCooldownRemaining > 0)
            return;

        isDashing = true;
        jumpRequested = false;
        dashTargetAlongDirection = rigidbody2d.position.x * facingDirection + dashDistance;
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (!isDashing)
            return;

        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.x * facingDirection < -0.7f)
            {
                EndDash();
                return;
            }
        }
    }

    private void EndDash()
    {
        isDashing = false;
        dashCooldownRemaining = dashCooldown;
        if (horizontalInput != 0f)
            facingDirection = horizontalInput > 0f ? 1 : -1;
    }

    public void ToggleRun()
    {
        if (isMovementLocked || isDashing)
            return;

        isRunning = !isRunning;
    }
}
