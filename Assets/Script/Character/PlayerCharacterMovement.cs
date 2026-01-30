using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCharacterMovement : MonoBehaviour
{
    // 移动参数
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float customGravity = 20f;
    [SerializeField] private float friction = 0.1f;
    [SerializeField] private float airResistance = 0.01f;

    // 地面检测
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;
    private bool isGrounded;

    // 组件引用
    private Rigidbody2D rb;
    private SpriteRenderer sr;

    // 移动输入
    private float moveInput;
    private bool jumpInput;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponentInChildren<SpriteRenderer>();

        rb.gravityScale = 0;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    private void Update()
    {
        // 应用自定义重力
        if (!isGrounded)
        {
            rb.AddForce(Vector2.down * customGravity * Time.deltaTime, ForceMode2D.Force);
        }
    }

    private void FixedUpdate()
    {
        HandleGroundCheck();
        HandleMovement();
        HandleGravity();
        HandleJump();
        HandleFriction();
    }

    private void HandleMovement()
    {
        // 计算目标速度
        float targetVelocityX = moveInput * moveSpeed;
        float velocityChangeX = targetVelocityX - rb.velocity.x;

        // 应用移动力
        rb.AddForce(Vector2.right * velocityChangeX, ForceMode2D.Impulse);

        // 空中阻力
        if (!isGrounded)
        {
            rb.velocity *= (1 - airResistance);
        }

        // 翻转角色

        if (moveInput > 0)
        {
            sr.flipX = false;
        }
        else if (moveInput < 0)
        {
            sr.flipX = true;
        }
    }

    private void HandleJump()
    {
        if (jumpInput && isGrounded)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            jumpInput = false; // 重置跳跃输入
        }
    }

    private void HandleFriction()
    {
        if (isGrounded && moveInput == 0)
        {
            // 当角色在地面上且没有移动输入时应用摩擦力
            rb.velocity = new Vector2(rb.velocity.x * (1 - friction), rb.velocity.y);
        }
    }

    // 地面检测
    private void HandleGroundCheck()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    // 处理重力
    private void HandleGravity()
    {
        if (!isGrounded)
        {
            rb.AddForce(Vector2.down * customGravity * Time.deltaTime, ForceMode2D.Force);
        }
    }

    // 设置移动输入
    public void SetMoveInput(float input)
    {
        moveInput = input;
    }

    // 设置跳跃输入
    public void SetJumpInput(bool input)
    {
        jumpInput = input;
    }

    // 绘制地面检测范围的 gizmos
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}