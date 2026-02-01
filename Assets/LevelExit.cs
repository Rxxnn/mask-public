using UnityEngine;
using UnityEngine.SceneManagement; // 必须引用这一行才能切换场景

public class LevelExit : MonoBehaviour
{
    [Header("设置")]
    [Tooltip("要加载的场景名字，必须和 Build Settings 里的一模一样")]
    public string sceneName = "level3"; // 默认填 level3，你也可以在面板里改

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 只有带有 "Player" 标签的物体撞击才生效
        if (other.CompareTag("Player"))
        {
            Debug.Log("玩家到达出口，正在前往: " + sceneName);
            SceneManager.LoadScene(sceneName);
        }
    }
}