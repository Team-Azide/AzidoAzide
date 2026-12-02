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

    private int facingDirection;

    private float dashCooldownRemaining;
    private bool isDashing;
    private float dashTargetAlongDirection;

    private bool isRunning;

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

    void Update()
    {
        float xVelocity = horizontalInput * moveSpeed;
        float yVelocity = rigidbody2d.linearVelocityY;
        if (isRunning)
            xVelocity *= runSpeedScale;

        if (isDashing)
        {
            float currentX = transform.position.x;
            bool reachedDashTarget = currentX * facingDirection >= dashTargetAlongDirection;
            if (reachedDashTarget)
                EndDash();
            else
            {
                xVelocity = facingDirection * dashSpeed;
                yVelocity = 0;
            }
        }

        rigidbody2d.linearVelocityX = xVelocity;
        rigidbody2d.linearVelocityY = yVelocity;

        dashCooldownRemaining = Mathf.MoveTowards(dashCooldownRemaining, 0, Time.deltaTime);
    }

    public void SetMoveInput(float moveInput)
    {
        if (isDashing)
            return;

        horizontalInput = moveInput;
        if (moveInput != 0)
            facingDirection = (int)moveInput;
    }

    public void RequestJump()
    {
        if (!isDashing)
            jumpRequested = true;
    }

    void FixedUpdate()
    {
        if (!jumpRequested)
            return;

        jumpRequested = false;
        if (isDashing || rigidbody2d.linearVelocityY > 0f || !IsGrounded())
            return;

        rigidbody2d.AddForceY(jumpForce, ForceMode2D.Impulse);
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
        if (isDashing || dashCooldownRemaining > 0)
            return;

        isDashing = true;

        float targetX = transform.position.x + facingDirection * dashDistance;
        dashTargetAlongDirection = targetX * facingDirection;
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
    }

    public void ToggleRun()
    {
        if (isDashing)
            return;

        isRunning = !isRunning;
    }
}
