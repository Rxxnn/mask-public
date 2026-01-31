using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Ghost : MonoBehaviour
{
    private float recordInterval = 0.1f; // 记录间隔（秒）
    private float ghostDuration = 3.0f; // 幻影持续时间（秒）


    private List<PlayerState> stateHistory;
    private Rigidbody2D ghostRigidbody;
    private SpriteRenderer ghostSpriteRenderer;
    private Coroutine playHistoryCoroutine; // 用于跟踪当前运行的协程

    void Awake()
    {
        ghostRigidbody = GetComponent<Rigidbody2D>();
        ghostSpriteRenderer = GetComponent<SpriteRenderer>();
    }

    // 初始化幻影并开始播放历史记录
    public void Initialize(List<PlayerState> history, float interval, float duration)
    {
        // 保存状态历史记录
        stateHistory = new List<PlayerState>(history);
        recordInterval = interval;
        ghostDuration = duration;

        gameObject.SetActive(true);

        // 如果已经有协程在运行，先停止它
        if (playHistoryCoroutine != null)
        {
            StopCoroutine(playHistoryCoroutine);
        }

        // 开始播放历史记录
        playHistoryCoroutine = StartCoroutine(PlayHistory());


        // // 取消之前的自动销毁
        // CancelInvoke("DestroyGhost");

        // // 设置新的自动销毁
        // Invoke("DestroyGhost", ghostDuration);
    }

    // 销毁幻影的辅助方法
    private void DestroyGhost()
    {
        gameObject.SetActive(false);
    }

    // 播放历史记录
    private IEnumerator PlayHistory()
    {
        // 暂停幻影的物理模拟
        if (ghostRigidbody != null)
        {
            ghostRigidbody.isKinematic = true;
        }

        // 让幻影跟随历史记录
        for (int i = 0; i < stateHistory.Count; i++)
        {
            PlayerState state = stateHistory[i];

            // 设置幻影位置和旋转
            transform.position = state.position;
            transform.rotation = state.rotation;

            // 更新幻影Sprite和翻转状态
            if (ghostSpriteRenderer != null)
            {
                if (state.currentSprite != null)
                {
                    ghostSpriteRenderer.sprite = state.currentSprite;
                }
                ghostSpriteRenderer.flipX = state.flipX;
            }

            // 等待下一个记录点的时间
            yield return new WaitForSeconds(recordInterval);
        }

        DestroyGhost();
    }
}