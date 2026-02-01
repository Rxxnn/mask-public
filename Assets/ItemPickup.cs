using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public enum ItemType
    {
        UnlockSkill_GhostEye,   // 解锁灵视 (Q)
        UnlockSkill_TimeRewind  // 解锁时光幻影 (R)
    }

    [Header("道具设置")]
    public ItemType itemType;
    
    [Header("如果类型是过场动画")]
    public string cutsceneID; 

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log($"捡到了道具: {itemType}");
            TriggerEffect(other.gameObject);
            Destroy(gameObject);
        }
    }

    private void TriggerEffect(GameObject playerObj)
    {
        // 尝试获取玩家身上的管理器（包括父物体，防止层级结构导致找不到）
        PlayerSkillManager skillManager = playerObj.GetComponent<PlayerSkillManager>();
        if (skillManager == null) skillManager = playerObj.GetComponentInParent<PlayerSkillManager>();

        if (skillManager == null)
        {
            Debug.LogError("捡到了道具，但在玩家身上找不到 PlayerSkillManager 脚本！");
            return;
        }

        switch (itemType)
        {
            case ItemType.UnlockSkill_GhostEye:
                skillManager.UnlockGhostEye();
                break;

            case ItemType.UnlockSkill_TimeRewind:
                skillManager.UnlockTimeRewind();
                break;
        }
    }
}