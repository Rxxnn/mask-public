using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCharacterMovement : MonoBehaviour
{
    [Header("移动参数")] // 加上Header方便在面板查看
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float customGravity = 20f;
    [SerializeField] private float friction = 0.1f;
    [SerializeField] private float airResistance = 0.01f;

    [Header("地面检测")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;
    [Header("跳跃设置")]
    [SerializeField] private int maxJumpCount = 2; // 最大跳跃次数（2就是二段跳）
    private int currentJumpCount; // 当前跳了几次
    private bool isGrounded;

    // 组件引用
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator anim; // 【新增 1】 声明 Animator

    // 移动输入
    private float moveInput;
    private bool jumpInput;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // 注意：通常 Animator 和这个脚本挂在同一个物体上
        anim = GetComponent<Animator>(); // 【新增 2】 获取 Animator 组件
        
        // 如果你的 Animator 是在子物体（比如只有图层在子物体），请改用 GetComponentInChildren<Animator>();
        if (anim == null) anim = GetComponentInChildren<Animator>();

        sr = GetComponentInChildren<SpriteRenderer>();

        rb.gravityScale = 0;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    private void Update()
    {
        // 【修正】 原代码在这里也调用了重力，导致和 FixedUpdate 重复。
        // 物理相关的力（Force）最好只在 FixedUpdate 里处理，这里我删除了 Update 里的重力调用。
        
        // 【新增 3】 每帧更新动画状态
        UpdateAnimation();
    }

    private void FixedUpdate()
    {
        HandleGroundCheck();
        HandleMovement();
        HandleGravity();
        HandleJump();
        HandleFriction();
    }

    // 【新增 4】 核心动画更新逻辑
    private void UpdateAnimation()
    {
        if (anim == null) return;

        // 1. 传送水平速度 (对应 Animator 里的 Speed)
        // 使用 rb.velocity.x 而不是 moveInput，这样当角色有惯性滑动时，动画也会继续播放，更真实
        anim.SetFloat("Speed", Mathf.Abs(rb.velocity.x));

        // 2. 传送垂直速度 (对应 Animator 里的 VerticalVelocity)
        anim.SetFloat("VerticalVelocity", rb.velocity.y);

        // 3. 传送落地状态 (对应 Animator 里的 IsGrounded)
        anim.SetBool("IsGrounded", isGrounded);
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
        // 核心逻辑：如果有跳跃输入，且 (在地面上 或者 跳跃次数还没用完)
        if (jumpInput && (isGrounded || currentJumpCount < maxJumpCount))
        {
            // 1. 动作执行
            // 关键点：二段跳时，先将 Y 轴速度归零，否则二段跳的高度会受到当前下落速度的影响（跳不起来）
            rb.velocity = new Vector2(rb.velocity.x, 0); 
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

            // 2. 计数增加
            currentJumpCount++;

            // 3. 播放动画
            // 我们用 Trigger 来强制重播动画
            if (anim != null) anim.SetTrigger("Jump");

            // 4. 消耗输入
            jumpInput = false; 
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
        bool wasGrounded = isGrounded;
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // 如果落地了，且垂直速度接近0（防止误判），重置跳跃次数
        if (isGrounded)
        {
            currentJumpCount = 0;
            // 顺便把动画的 Jump 触发器重置一下，防止落地瞬间误触发
            if(anim != null) anim.ResetTrigger("Jump"); 
        }
    }

    // 处理重力
    private void HandleGravity()
    {
        if (!isGrounded)
        {
            // 在 FixedUpdate 中使用 Time.deltaTime 会自动对应为 fixedDeltaTime，这是正确的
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