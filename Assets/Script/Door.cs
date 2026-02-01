using UnityEngine;
using System.Collections; // 引入协程需要的命名空间
using System.Collections.Generic;

public class Door : MonoBehaviour
{
    [Header("需同时按下的按钮ID")]
    [Tooltip("填入所有能触发这个门的压力板ID")]
    [SerializeField] private string[] requiredTriggerIDs;

    [Header("开门动画设置")]
    [Tooltip("门向上移动的距离 (米)")]
    [SerializeField] private float moveDistance = 100.0f; 
    
    [Tooltip("门移动的速度")]
    [SerializeField] private float moveSpeed = 2.0f;

    // 记录是否已经永久打开了
    private bool isPermanentlyOpened = false;
    private HashSet<string> pressedButtonIDs = new HashSet<string>();

    private void Awake()
    {
        PressurePlate.OnPlateToggled += HandleDoorToggle;
    }

    private void OnDestroy()
    {
        PressurePlate.OnPlateToggled -= HandleDoorToggle;
    }

    private void HandleDoorToggle(string id, bool isPressed)
    {
        // 0. 如果门已经永久打开了，直接返回
        if (isPermanentlyOpened) return;

        // 1. 检查ID是否匹配
        if (!IsRequiredID(id)) return;

        // 2. 更新状态名单
        if (isPressed)
        {
            pressedButtonIDs.Add(id);
        }
        else
        {
            pressedButtonIDs.Remove(id);
        }

        // 3. 检查是否所有按钮都按下了
        if (pressedButtonIDs.Count == requiredTriggerIDs.Length)
        {
            OpenDoorPermanently();
        }
    }

    private void OpenDoorPermanently()
    {
        Debug.Log("条件满足，门开始升起！");
        
        isPermanentlyOpened = true;

        // 启动协程来处理平滑移动
        // 使用 StartCoroutine 可以在不卡住游戏主线程的情况下执行动画
        StartCoroutine(MoveDoorUpRoutine());

        // 优化：取消订阅事件，后续不再响应任何压力板变化
        PressurePlate.OnPlateToggled -= HandleDoorToggle;
    }

    // ★★★ 核心修改：使用协程实现平滑移动 ★★★
    private IEnumerator MoveDoorUpRoutine()
    {
        // 记录起始位置
        Vector3 startPos = transform.position;
        // 计算目标位置 (当前位置 + 向上 * 距离)
        Vector3 targetPos = startPos + Vector3.up * moveDistance;

        // 当门还没有到达目标位置时，持续循环
        // Vector3.Distance 用于检查当前位置和目标位置的距离
        while (Vector3.Distance(transform.position, targetPos) > 0.01f)
        {
            // MoveTowards 匀速移动：从当前位置移向目标位置，步长为 speed * deltaTime
            transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);

            // 暂停一帧，下一帧继续执行
            yield return null; 
        }

        // 确保最后严丝合缝地停在目标点
        transform.position = targetPos;
        
        Debug.Log("门已完全升起并锁定。");
    }

    private bool IsRequiredID(string id)
    {
        for (int i = 0; i < requiredTriggerIDs.Length; i++)
        {
            if (requiredTriggerIDs[i] == id) return true;
        }
        return false;
    }
}