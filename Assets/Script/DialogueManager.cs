using UnityEngine;
using System;

/// <summary>
/// 对话管理器：管理对话显示与流程（带兜底，不会因为没UI/没配置而崩）
/// </summary>
public class DialogueManager : MonoBehaviour
{
    // 单例实例
    public static DialogueManager Instance { get; private set; }

    // 方便外部判断：Instance 是否存在
    public static bool IsReady => Instance != null;

    // 当前对话
    private Dialogue currentDialogue;
    // 当前对话索引
    private int currentLineIndex = 0;
    // 是否正在显示对话
    private bool isDialogueActive = false;

    [Header("UI组件（可不填；不填则自动跳过对话）")]
    public TMPro.TextMeshProUGUI dialogueText;
    public GameObject dialoguePanel;

    // 定义对话结束回调委托
    public delegate void DialogueEndCallback();
    // 当前对话的结束回调
    private DialogueEndCallback currentDialogueEndCallback;

    [Header("可选：自动查找UI（按名字找，找不到就跳过对话）")]
    [SerializeField] private bool autoFindUIIfMissing = true;
    [SerializeField] private string dialoguePanelName = "Panel";
    [SerializeField] private string dialogueTextName = "Text (TMP)";

    private void Awake()
    {
        // 更稳的单例：只保留一个
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // 初始收起
        SafeHideUI();
        isDialogueActive = false;
        currentDialogue = null;
        currentLineIndex = 0;
        currentDialogueEndCallback = null;
    }

    /// <summary>
    /// 开始显示对话
    /// - 如果 dialogue 为空 / 没台词：直接结束并回调
    /// - 如果 UI 未配置且找不到：直接跳过对话并回调（不阻塞流程）
    /// </summary>
    public void StartDialogue(Dialogue dialogue, DialogueEndCallback endCallback = null)
    {
        currentDialogueEndCallback = endCallback;

        // 对话对象无效：直接结束并回调
        if (dialogue == null || dialogue.dialogueLines == null || dialogue.dialogueLines.Count == 0)
        {
            // 直接结束（会触发回调）
            EndDialogue();
            return;
        }

        currentDialogue = dialogue;
        currentLineIndex = 0;

        // 确保 UI 可用（可自动找）
        EnsureUI();

        // 如果 UI 还是不可用：直接跳过对话，不阻塞Boss
        if (dialoguePanel == null || dialogueText == null)
        {
            Debug.LogWarning("[DialogueManager] UI missing in this scene. Dialogue will be skipped.");
            EndDialogue(); // 会触发回调
            return;
        }

        // 开始对话
        isDialogueActive = true;
        dialoguePanel.SetActive(true);
        DisplayNextLine();
    }

    /// <summary>
    /// 显示下一行对话
    /// </summary>
    public void DisplayNextLine()
    {
        if (!isDialogueActive)
            return;

        if (currentDialogue == null || currentDialogue.dialogueLines == null)
        {
            EndDialogue();
            return;
        }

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
            EndDialogue();
        }
    }

    /// <summary>
    /// 结束对话（一定会尝试触发回调一次）
    /// </summary>
    public void EndDialogue()
    {
        isDialogueActive = false;

        SafeHideUI();

        // 防止回调被多次触发：取出来后清空再调用
        var cb = currentDialogueEndCallback;
        currentDialogueEndCallback = null;

        currentDialogue = null;
        currentLineIndex = 0;

        if (cb != null)
        {
            try { cb(); }
            catch (Exception e) { Debug.LogError("[DialogueManager] EndCallback exception: " + e); }
        }
    }

    /// <summary>
    /// 是否正在显示对话
    /// </summary>
    public bool IsDialogueActive()
    {
        return isDialogueActive;
    }

    private void Update()
    {
        // 没UI也不应该卡住：active=true 说明UI是有的
        if (isDialogueActive && Input.GetKeyDown(KeyCode.Mouse0))
        {
            DisplayNextLine();
        }
    }

    // ---------- 内部工具 ----------

    private void EnsureUI()
    {
        if (!autoFindUIIfMissing)
            return;

        // Panel 缺失：按名字找
        if (dialoguePanel == null && !string.IsNullOrEmpty(dialoguePanelName))
        {
            var go = GameObject.Find(dialoguePanelName);
            if (go != null) dialoguePanel = go;
        }

        // Text 缺失：按名字找（先在 panel 下找）
        if (dialogueText == null && !string.IsNullOrEmpty(dialogueTextName))
        {
            if (dialoguePanel != null)
            {
                var t = dialoguePanel.transform.Find(dialogueTextName);
                if (t != null) dialogueText = t.GetComponent<TMPro.TextMeshProUGUI>();
            }

            // panel 下找不到，再全场景找
            if (dialogueText == null)
            {
                var go = GameObject.Find(dialogueTextName);
                if (go != null) dialogueText = go.GetComponent<TMPro.TextMeshProUGUI>();
            }
        }
    }

    private void SafeHideUI()
    {
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
    }
}
