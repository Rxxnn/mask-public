using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCharacterMovement : MonoBehaviour
{
    [Header("移动参数")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float customGravity = 20f;
    [SerializeField] private float friction = 0.1f;
    [SerializeField] private float airResistance = 0.01f;

    [Header("地面检测")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    private bool isGrounded;

    // 组件引用
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator anim;

    // 移动输入
    private float moveInput;
    private bool jumpInput;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>(); 
        
        if (anim == null) anim = GetComponentInChildren<Animator>();

        sr = GetComponentInChildren<SpriteRenderer>();

        rb.gravityScale = 0;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    private void Update()
    {
        UpdateAnimation();
    }

    private void FixedUpdate()
    {
        HandleGroundCheck();
        HandleMovement();
        HandleGravity();
        HandleJump(); // 跳跃逻辑在里面修改了
        HandleFriction();
    }

    private void UpdateAnimation()
    {
        if (anim == null) return;

        anim.SetFloat("Speed", Mathf.Abs(rb.velocity.x));
        anim.SetFloat("VerticalVelocity", rb.velocity.y);
        anim.SetBool("IsGrounded", isGrounded);
    }

    private void HandleMovement()
    {
        float targetVelocityX = moveInput * moveSpeed;
        float velocityChangeX = targetVelocityX - rb.velocity.x;

        rb.AddForce(Vector2.right * velocityChangeX, ForceMode2D.Impulse);

        if (!isGrounded)
        {
            rb.velocity *= (1 - airResistance);
        }

        if (moveInput > 0)
        {
            sr.flipX = false;
        }
        else if (moveInput < 0)
        {
            sr.flipX = true;
        }
    }

    // ★★★ 这里是修复后的跳跃逻辑 ★★★
    private void HandleJump()
    {
        if (jumpInput)
        {
            // 只有在地面上才真正起跳
            if (isGrounded)
            {
                rb.velocity = new Vector2(rb.velocity.x, 0); 
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

                if (anim != null) anim.SetTrigger("Jump");
                
                isGrounded = false; 
            }

            // 无论是否起跳，只要处理过这个输入，就立刻重置。
            // 这样如果你在空中按了，isGrounded 是 false，跳跃不执行，
            // 但 jumpInput 依然会被设为 false。落地时就没有存留的指令了。
            jumpInput = false; 
        }
    }

    private void HandleFriction()
    {
        if (isGrounded && moveInput == 0)
        {
            rb.velocity = new Vector2(rb.velocity.x * (1 - friction), rb.velocity.y);
        }
    }

    private void HandleGroundCheck()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (isGrounded)
        {
            if(anim != null) anim.ResetTrigger("Jump"); 
        }
    }

    private void HandleGravity()
    {
        if (!isGrounded)
        {
            rb.AddForce(Vector2.down * customGravity * Time.deltaTime, ForceMode2D.Force);
        }
    }

    public void SetMoveInput(float input)
    {
        moveInput = input;
    }

    public void SetJumpInput(bool input)
    {
        jumpInput = input;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}