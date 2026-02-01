using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransitions : MonoBehaviour
{
    [Header("过场动画")]
    [SerializeField] private Animator transitionAnim;

    [Header("要加载的场景名")]
    [SerializeField] private string sceneName;

    public Transform player;
    private bool isLoading = false;

    void Update()
    {
        if (isLoading) return;
        if (player == null) return;
        if (Camera.main == null) return;

        // 获取屏幕右边界（世界坐标）
        float rightEdge = Camera.main.ViewportToWorldPoint(new Vector3(1, 0, 0)).x;

        if (player.position.x >= rightEdge)
        {
            StartCoroutine(LoadScene());
        }
    }

    IEnumerator LoadScene()
    {
        isLoading = true;

        if (transitionAnim != null)
        {
            transitionAnim.SetTrigger("end");
            yield return new WaitForSeconds(2f);
        }

        SceneManager.LoadScene(sceneName);
    }
}

