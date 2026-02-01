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

    // ✅ ADDED: 让 PlayerController 或其他脚本能读到接地状态（可选）
    public bool IsGrounded => isGrounded;

    // 组件引用
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator anim;

    // 移动输入
    private float moveInput;
    private bool jumpInput;

    // ✅ ADDED: 音效组件引用
    private PlayerAudio playerAudio;

    // ✅ ADDED: 落地检测（上一帧是否接地）
    private bool wasGrounded;

    // ✅ ADDED: 脚步声计时器 & 间隔（你可在 Inspector 调）
    [Header("音效 - 脚步声")]
    [SerializeField] private float footstepInterval = 0.25f; // 0.2~0.35 常见
    private float footstepTimer = 0f;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>(); 
        
        if (anim == null) anim = GetComponentInChildren<Animator>();

        sr = GetComponentInChildren<SpriteRenderer>();

        rb.gravityScale = 0;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        // ✅ ADDED: 获取 PlayerAudio（如果没挂不会报错，只是不响）
        playerAudio = GetComponent<PlayerAudio>();
        if (playerAudio == null)
        {
            Debug.LogWarning("[PlayerCharacterMovement] PlayerAudio missing on Player. No SFX will play.");
        }

        // ✅ ADDED: 初始化 wasGrounded（避免开场落地音误触发）
        wasGrounded = false;
    }

    private void Update()
    {
        UpdateAnimation();
    }

    private void FixedUpdate()
    {
        HandleGroundCheck();

        // ✅ ADDED: 在处理移动/跳跃前做“落地事件检测”
        HandleLandingSFX();   // ✅ ADDED

        HandleMovement();
        HandleGravity();
        HandleJump();
        HandleFriction();

        // ✅ ADDED: 脚步声（基于移动+接地）
        HandleFootstepSFX();  // ✅ ADDED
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

    // ★★★ 跳跃逻辑 ★★★
    private void HandleJump()
    {
        if (jumpInput)
        {
            if (isGrounded)
            {
                rb.velocity = new Vector2(rb.velocity.x, 0); 
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

                if (anim != null) anim.SetTrigger("Jump");

                // ✅ ADDED: 真正起跳那一刻播放 Jump 音效（3个随机）
                playerAudio?.PlayJump();

                isGrounded = false; 
            }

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

    // ✅ ADDED: 落地音效（从空中 -> 落地 的瞬间触发一次）
    private void HandleLandingSFX()
    {
        // wasGrounded: 上一帧是否接地
        // isGrounded: 这一帧是否接地
        if (!wasGrounded && isGrounded)
        {
            // 刚从空中落地
            playerAudio?.PlayLanding();
        }

        wasGrounded = isGrounded;
    }

    // ✅ ADDED: 脚步声（在地面 + 有水平移动时，按间隔播放）
    private void HandleFootstepSFX()
    {
        if (playerAudio == null) return;

        // 用速度判断移动更稳（比 moveInput 更真实）
        bool isMoving = Mathf.Abs(rb.velocity.x) > 0.1f;

        if (isGrounded && isMoving)
        {
            footstepTimer += Time.fixedDeltaTime;
            if (footstepTimer >= footstepInterval)
            {
                footstepTimer = 0f;
                playerAudio.PlayFootstep(); // 6个轮播+不连续重复
            }
        }
        else
        {
            footstepTimer = 0f;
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
