using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// 对话管理器，负责管理对话的显示和控制
/// </summary>
public class DialogueManager : MonoBehaviour
{
    // 单例实例
    public static DialogueManager Instance { get; private set; }
    // 当前对话
    private Dialogue currentDialogue;
    // 当前对话索引
    private int currentLineIndex = 0;
    // 是否正在显示对话
    private bool isDialogueActive = false;

    // 对话显示的UI组件
    [Header("UI组件")]
    public TMPro.TextMeshProUGUI dialogueText;
    public GameObject dialoguePanel;

    private void Awake()
    {
        // 实现单例模式
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        EndDialogue();
    }

    // 定义对话结束回调委托
    public delegate void DialogueEndCallback();

    // 当前对话的结束回调
    private DialogueEndCallback currentDialogueEndCallback;

    /// <summary>
    /// 开始显示对话
    /// </summary>
    /// <param name="dialogue">要显示的对话对象</param>
    /// <param name="endCallback">对话结束后的回调方法</param>
    public void StartDialogue(Dialogue dialogue, DialogueEndCallback endCallback = null)
    {
        currentDialogue = dialogue;
        currentLineIndex = 0;
        isDialogueActive = true;
        currentDialogueEndCallback = endCallback;

        // 显示对话面板
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(true);
        }

        // 显示第一行对话
        DisplayNextLine();
    }

    /// <summary>
    /// 显示下一行对话
    /// </summary>
    public void DisplayNextLine()
    {
        Debug.Log("DisplayNextLine: " + currentLineIndex);
        if (currentLineIndex < currentDialogue.dialogueLines.Count)
        {
            // 显示当前行对话
            if (dialogueText != null)
            {
                dialogueText.text = currentDialogue.dialogueLines[currentLineIndex];
            }
            currentLineIndex++;
        }
        else
        {
            // 对话结束
            EndDialogue();
        }
    }

    /// <summary>
    /// 结束对话
    /// </summary>
    public void EndDialogue()
    {
        Debug.Log("EndDialogue");
        isDialogueActive = false;

        // 隐藏对话面板
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }

        // 执行对话结束回调
        if (currentDialogueEndCallback != null)
        {
            currentDialogueEndCallback();
            currentDialogueEndCallback = null;
        }

        currentDialogue = null;
        currentLineIndex = 0;
    }

    /// <summary>
    /// 检查是否正在显示对话
    /// </summary>
    /// <returns>是否正在显示对话</returns>
    public bool IsDialogueActive()
    {
        return isDialogueActive;
    }

    private void Update()
    {
        if (isDialogueActive && Input.GetKeyDown(KeyCode.Mouse0))
        {
            DisplayNextLine();
        }
    }
}