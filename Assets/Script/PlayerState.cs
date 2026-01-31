using UnityEngine;

// 记录玩家状态的数据结构
[System.Serializable]
public class PlayerState
{
    public Vector3 position;
    public Quaternion rotation;
    public float timestamp;
    public Sprite currentSprite;
    public bool flipX;
}