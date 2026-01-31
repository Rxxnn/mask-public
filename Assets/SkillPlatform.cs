using UnityEngine;
using System.Collections; // 必须引用这个才能用协程

public class SkillPlatform : MonoBehaviour
{
    public enum PlatformType
    {
        // 1. 普通块（不挂脚本即可）
        
        // 2. 只有开了技能才能看见
        ShowWhenSkillActive, 
        
        // 3. 开了技能就消失
        HideWhenSkillActive    
    }

    [Header("地块类型设置")]
    public PlatformType type;

    [Header("延迟设置")]
    [SerializeField] private float disappearDelay = 1.0f; // 消失延迟时间

    private SpriteRenderer sr;
    private Collider2D col;
    
    // 用来记录当前正在运行的延迟协程，防止连按冲突
    private Coroutine currentCoroutine;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    private void OnEnable()
    {
        PlayerSkillManager.OnSkillToggled += HandleSkillChange;
    }

    private void OnDisable()
    {
        PlayerSkillManager.OnSkillToggled -= HandleSkillChange;
    }

    private void Start()
    {
        // 初始化：由 PlayerSkillManager 决定初始状态，这里我们假设初始是关闭的
        // 初始设置不需要延迟，直接瞬间完成
        UpdateStateImmediate(false); 
    }

    private void HandleSkillChange(bool isSkillActive)
    {
        // 1. 计算目标状态：这个地块最终应该是“存在”还是“不存在”？
        bool shouldExist = false;

        switch (type)
        {
            case PlatformType.ShowWhenSkillActive:
                shouldExist = isSkillActive;
                break;

            case PlatformType.HideWhenSkillActive:
                shouldExist = !isSkillActive;
                break;
        }

        // 2. 根据目标状态决定是“瞬间出现”还是“延迟消失”
        if (shouldExist)
        {
            //情况 A：需要出现 (Show)
            // 如果之前正在准备消失（倒计时中），立刻打断它！
            if (currentCoroutine != null) StopCoroutine(currentCoroutine);
            
            // 瞬间显示出来（为了手感，出现不能有延迟）
            SetPlatformActive(true);
            
            // (可选) 恢复颜色不透明
            if(sr != null) sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 1f);
        }
        else
        {
            // 情况 B：需要消失 (Hide)
            // 开启协程，延迟一会儿再消失
            // 如果已经在倒计时了，就不用管了，或者重置倒计时
            if (currentCoroutine != null) StopCoroutine(currentCoroutine);
            currentCoroutine = StartCoroutine(DisableWithDelay());
        }
    }

    // 瞬间更新状态的辅助函数（用于初始化）
    private void UpdateStateImmediate(bool isSkillActive)
    {
        bool shouldExist = false;
        if (type == PlatformType.ShowWhenSkillActive) shouldExist = isSkillActive;
        else if (type == PlatformType.HideWhenSkillActive) shouldExist = !isSkillActive;
        SetPlatformActive(shouldExist);
    }

    // 实际控制组件开关的函数
    private void SetPlatformActive(bool active)
    {
        if (sr != null) sr.enabled = active;
        if (col != null) col.enabled = active;
    }

    // ★★★ 核心协程：处理延迟消失 ★★★
    IEnumerator DisableWithDelay()
    {
        // (可选优化) 为了让玩家知道“我要消失了”，我们可以让它变半透明
        // 如果不需要视觉提示，可以把这行删掉
        if (sr != null) sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 0.5f);

        // 等待指定的时间
        yield return new WaitForSeconds(disappearDelay);

        // 时间到，彻底关闭
        SetPlatformActive(false);

        // 恢复颜色（为下次出现做准备）
        if (sr != null) sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 1f);
        
        currentCoroutine = null;
    }
}