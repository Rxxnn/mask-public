using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public enum ItemType
    {
        UnlockSkill_GhostEye, // 解锁透视技能
    }

    [Header("道具设置")]
    public ItemType itemType;
    
    [Header("如果类型是过场动画")]
    public string cutsceneID; // 比如 "Level1_Intro"

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 检查是不是玩家撞到了道具
        if (other.CompareTag("Player"))
        {
            TriggerEffect(other.gameObject);
            
            // 拾取后销毁道具自己
            Destroy(gameObject);
        }
    }

    private void TriggerEffect(GameObject player)
    {
        // 获取玩家身上的技能管理器
        PlayerSkillManager skillManager = player.GetComponent<PlayerSkillManager>();

        switch (itemType)
        {
            case ItemType.UnlockSkill_GhostEye:
                if (skillManager != null)
                {
                    skillManager.UnlockGhostEye();
                    // 这里可以加一个获得物品的音效或UI弹窗
                }
                break;
                
        }
    }
}