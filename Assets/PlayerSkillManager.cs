using UnityEngine;
using System;
using System.Collections.Generic;

public class PlayerSkillManager : MonoBehaviour
{
    // ================== 技能 1：灵视 (Ghost Eye - Q键) ==================
    [Header("技能 1：灵视 (Ghost Eye)")]
    public bool hasGhostEyeSkill = false; 
    public bool isGhostEyeActive = false; 
    public static event Action<bool> OnSkillToggled;

    // ================== 技能 2：时光幻影 (Time Rewind - R键) ==================
    [Header("技能 2：时光幻影 (Time Rewind)")]
    public bool hasTimeRewindSkill = false; // 是否解锁了R键技能
    public float recordDuration = 3.0f;     // 记录最长时长
    public float recordInterval = 0.1f;     // 采样间隔
    public float ghostDuration = 3.0f;      // 幻影存活时间
    public GameObject ghostPrefab;          // 拖入你的 Ghost 预制体

    // --- 内部变量 ---
    private List<PlayerState> stateHistory = new List<PlayerState>();
    private float recordTimer = 0f;
    private bool isRewinding = false;
    private GameObject currentGhost;
    private Rigidbody2D rb;
    private SpriteRenderer sr;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        ResetSkills();
    }

    private void Update()
    {
        // ----------- 处理 灵视 (Q) -----------
        if (hasGhostEyeSkill && Input.GetKeyDown(KeyCode.Q))
        {
            ToggleGhostEye();
        }

        // ----------- 处理 时光幻影 (R) -----------
        // 只有解锁了技能，才开始记录和响应按键
        if (hasTimeRewindSkill)
        {
            // 持续记录玩家状态
            RecordPlayerState();

            // 按下 R 键且不在倒放中，且有足够的历史记录
            if (Input.GetKeyDown(KeyCode.R) && !isRewinding && stateHistory.Count > 0)
            {
                RewindTime();
            }
        }
    }

    // ================== 灵视逻辑 ==================
    private void ToggleGhostEye()
    {
        isGhostEyeActive = !isGhostEyeActive;
        Debug.Log("灵视状态切换为：" + isGhostEyeActive);
        OnSkillToggled?.Invoke(isGhostEyeActive);
    }

    public void UnlockGhostEye()
    {
        hasGhostEyeSkill = true;
        Debug.Log("【解锁技能】获得了灵视能力！按 Q 使用。");
    }

    // ================== 时光幻影逻辑 ==================
    public void UnlockTimeRewind()
    {
        hasTimeRewindSkill = true;
        stateHistory.Clear(); // 解锁时清空一下历史，防止脏数据
        Debug.Log("【解锁技能】获得了时光幻影能力！按 R 使用。");
    }

    private void RecordPlayerState()
    {
        if (isRewinding) return; // 倒带时不要记录

        recordTimer += Time.deltaTime;

        if (recordTimer >= recordInterval)
        {
            PlayerState currentState = new PlayerState();
            currentState.position = transform.position;
            currentState.rotation = transform.rotation;
            currentState.timestamp = Time.time;
            currentState.currentSprite = sr.sprite;
            currentState.flipX = sr.flipX;

            stateHistory.Add(currentState);

            // 移除超时的旧记录，保持列表不要无限增长
            float oldestAllowedTime = Time.time - recordDuration;
            // 检查列表是否为空以及第一条的时间
            while (stateHistory.Count > 0 && stateHistory[0].timestamp < oldestAllowedTime)
            {
                stateHistory.RemoveAt(0);
            }

            recordTimer = 0f;
        }
    }

    private void RewindTime()
    {
        isRewinding = true;
        Debug.Log("释放幻影！");

        // 1. 瞬间回到 3 秒前的位置 (列表最开始的位置)
        if (stateHistory.Count > 0)
        {
            PlayerState pastState = stateHistory[0];
            transform.position = pastState.position;
            transform.rotation = pastState.rotation;
            if(rb != null) rb.velocity = Vector2.zero; // 归零速度，防止惯性
            if(sr != null) 
            {
                sr.sprite = pastState.currentSprite;
                sr.flipX = pastState.flipX;
            }
        }

        // 2. 在当前位置（也就是刚刚瞬移到的位置）生成幻影
        CreateGhost();

        // 3. 清空历史，重置状态
        stateHistory.Clear();
        isRewinding = false;
    }

    private void CreateGhost()
    {
        if (ghostPrefab == null)
        {
            Debug.LogError("请在 PlayerSkillManager 中赋值 Ghost Prefab！");
            return;
        }

        // 如果旧幻影还在，先销毁或复用
        if (currentGhost != null)
        {
            currentGhost.SetActive(false); // 或者 Destroy(currentGhost);
        }

        // 生成新幻影
        currentGhost = Instantiate(ghostPrefab, transform.position, transform.rotation);

        // 初始化幻影数据
        Ghost ghostComponent = currentGhost.GetComponent<Ghost>();
        if (ghostComponent != null)
        {
            ghostComponent.Initialize(stateHistory, recordInterval, ghostDuration);
        }
    }

    // ================== 通用逻辑 ==================
    public void ResetSkills()
    {
        hasGhostEyeSkill = false;
        hasTimeRewindSkill = false;
        isGhostEyeActive = false;
        isRewinding = false;
        stateHistory.Clear();
        
        OnSkillToggled?.Invoke(false);
    }

    private void OnDestroy()
    {
        OnSkillToggled = null;
    }
}