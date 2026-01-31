using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 对话数据类，用于存储一组对话文本
/// </summary>
[CreateAssetMenu(fileName = "NewDialogue", menuName = "ScriptableObjects/Dialogue", order = 1)]
public class Dialogue : ScriptableObject
{
    /// <summary>
    /// 对话文本列表
    /// </summary>
    [TextArea(3, 10)] // 提供多行文本输入区域
    public List<string> dialogueLines = new List<string>();
}