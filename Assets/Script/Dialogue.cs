using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 对话数据类（安全增强版）
/// </summary>
[CreateAssetMenu(fileName = "NewDialogue", menuName = "ScriptableObjects/Dialogue", order = 1)]
public class Dialogue : ScriptableObject
{
    [Header("对话内容")]
    [TextArea(3, 10)]
    public List<string> dialogueLines = new List<string>();

    [Header("可选设置")]
    [Tooltip("如果为 true，当没有 UI 或 Manager 时会自动跳过对话")]
    public bool allowSkipIfNoUI = true;

    /// <summary>
    /// 是否有有效内容
    /// </summary>
    public bool HasContent()
    {
        return dialogueLines != null && dialogueLines.Count > 0;
    }

    /// <summary>
    /// 获取指定索引的对话内容（安全）
    /// </summary>
    public string GetLine(int index)
    {
        if (!HasContent())
            return string.Empty;

        if (index < 0 || index >= dialogueLines.Count)
            return string.Empty;

        return dialogueLines[index];
    }

    /// <summary>
    /// 对话总行数
    /// </summary>
    public int LineCount()
    {
        if (!HasContent())
            return 0;

        return dialogueLines.Count;
    }
}
