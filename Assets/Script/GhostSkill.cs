using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// 幻影技能，enable时启用，disable时禁用
public class GhostSkill : MonoBehaviour
{
    public float recordDuration = 3.0f; // 记录持续时间（秒）
    public float recordInterval = 0.1f; // 记录间隔（秒）
    public KeyCode rewindKey = KeyCode.R; // 倒放按键
    public GameObject ghostPrefab; // 幻影预制体
    public float ghostDuration = 3.0f; // 幻影持续时间（秒）

    // 内部变量
    private List<PlayerState> stateHistory = new List<PlayerState>();
    private float recordTimer = 0f;
    private bool isRewinding = false;
    private GameObject currentGhost;
    private Rigidbody2D playerRigidbody;
    private SpriteRenderer playerSpriteRenderer;


    void Start()
    {
        // 获取玩家组件
        playerRigidbody = GetComponent<Rigidbody2D>();
        playerSpriteRenderer = GetComponent<SpriteRenderer>();

    }

    void OnEnable()
    {
        // 初始化状态历史记录
        stateHistory = new List<PlayerState>();
    }


    void Update()
    {
        // 记录玩家状态（无论是否在倒放，都继续记录新状态）
        RecordPlayerState();

        // 检测倒放按键
        if (Input.GetKeyDown(rewindKey) && !isRewinding && stateHistory.Count > 0)
        {
            RewindTime();
        }
    }

    void OnDisable()
    {
        if (currentGhost != null)
        {
            currentGhost.SetActive(false);
        }
    }

    // 记录玩家当前状态
    private void RecordPlayerState()
    {
        recordTimer += Time.deltaTime;

        // 按固定间隔记录
        if (recordTimer >= recordInterval)
        {
            // 创建新的状态记录
            PlayerState currentState = new PlayerState();
            currentState.position = transform.position;
            currentState.rotation = transform.rotation;
            currentState.timestamp = Time.time;
            currentState.currentSprite = playerSpriteRenderer.sprite; // 记录当前Sprite
            currentState.flipX = playerSpriteRenderer.flipX; // 记录翻转状态
            currentState.flipX = playerSpriteRenderer.flipX; // 记录水平翻转状态

            // 添加到历史记录
            stateHistory.Add(currentState);

            // 移除超出记录时长的旧记录
            float oldestAllowedTime = Time.time - recordDuration;
            while (stateHistory.Count > 0 && stateHistory[0].timestamp < oldestAllowedTime)
            {
                stateHistory.RemoveAt(0);
            }

            recordTimer = 0f;
        }
    }

    // 时间倒放协程
    private void RewindTime()
    {
        isRewinding = true;

        //恢复到3秒前的位置
        playerRigidbody.position = stateHistory[0].position;
        playerRigidbody.rotation = stateHistory[0].rotation.eulerAngles.z;
        playerSpriteRenderer.sprite = stateHistory[0].currentSprite; // 恢复Sprite
        playerSpriteRenderer.flipX = stateHistory[0].flipX; // 恢复翻转状态

        // 创建幻影
        CreateGhost();

        stateHistory.Clear();

        isRewinding = false;
    }

    // 创建幻影并让其重复玩家的动作
    private void CreateGhost()
    {
        if (ghostPrefab == null || stateHistory.Count == 0)
            return;

        // 如果幻影不存在，则创建新幻影
        if (currentGhost == null)
        {
            currentGhost = Instantiate(ghostPrefab, transform.position, transform.rotation);
        }

        // 获取Ghost组件并初始化
        Ghost ghostComponent = currentGhost.GetComponent<Ghost>();
        if (ghostComponent != null)
        {
            ghostComponent.Initialize(stateHistory, recordInterval, ghostDuration);
        }
    }
}