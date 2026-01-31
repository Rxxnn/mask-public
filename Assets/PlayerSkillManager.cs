using UnityEngine;
using System; // 需要引用这个来使用 Action

public class PlayerSkillManager : MonoBehaviour
{
    [Header("状态监控")]
    public bool hasGhostEyeSkill = false; // 是否捡到了技能道具
    public bool isSkillActive = false;    // 当前技能是否开启

    // 定义一个事件：当技能状态改变时通知所有方块
    // 参数 bool 代表：true=开启技能状态，false=关闭
    public static event Action<bool> OnSkillToggled;

    private void Start()
    {
        // 游戏开始时，确保状态重置（防止跨关卡数据残留）
        ResetSkills();
    }

    private void Update()
    {
        // 只有拥有技能时，才能按 Q 切换
        if (hasGhostEyeSkill && Input.GetKeyDown(KeyCode.Q))
        {
            Debug.Log("检测到了 Q 键按下！准备切换技能..."); // 🛑 测试点 1
            ToggleSkill();
        }
        else if (Input.GetKeyDown(KeyCode.Q) && !hasGhostEyeSkill)
        {
             Debug.Log("按了 Q，但是 hasGhostEyeSkill 是 false，没捡到道具？"); // 🛑 测试点 2
        }
    }

    private void ToggleSkill()
    {
        isSkillActive = !isSkillActive;
        
        Debug.Log("技能状态切换为：" + isSkillActive); // 🛑 测试点 3

        // 广播事件
        if (OnSkillToggled != null)
        {
            Debug.Log("信号广播成功，正在通知所有方块..."); // 🛑 测试点 4
            OnSkillToggled.Invoke(isSkillActive);
        }
        else
        {
            Debug.LogWarning("信号发出去了，但是没有方块在监听 (OnSkillToggled 为空)！"); // 🛑 测试点 5
        }
    }
    public void UnlockGhostEye()
    {
        hasGhostEyeSkill = true;
        Debug.Log("获得了灵视能力！按 Q 使用。");
    }

    // 进入下一关时调用此方法（可以在 SceneManager 加载时调用，或者在 Start 自动调用）
    public void ResetSkills()
    {
        hasGhostEyeSkill = false;
        isSkillActive = false;
        // 广播一次关闭信号，确保所有方块复位
        OnSkillToggled?.Invoke(false);
    }
    
    // 脚本销毁时清空事件，防止内存泄漏
    private void OnDestroy()
    {
        OnSkillToggled = null; 
    }
}