using UnityEngine;

public class CameraFollowXAxis : MonoBehaviour
{
    [Header("跟随目标")]
    [SerializeField] private Transform target;
    
    [Header("边界设置")]
    [SerializeField] private float minX = -10f;
    [SerializeField] private float maxX = 10f;
    
    [Header("跟随参数")]
    [SerializeField] private float smoothSpeed = 5f;
    
    private Vector3 originalPosition;
    
    void Start()
    {
        // 保存摄像机初始位置
        originalPosition = transform.position;
        
        // 如果没有设置目标，尝试查找玩家
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.transform;
            }
        }
    }
    
    void LateUpdate()
    {
        if (target == null) return;
        
        // 获取目标X坐标
        float targetX = target.position.x;
        
        // 限制在边界范围内
        targetX = Mathf.Clamp(targetX, minX, maxX);
        
        // 创建新位置，只改变X轴，保持Y和Z不变
        Vector3 targetPosition = new Vector3(targetX, originalPosition.y, originalPosition.z);
        
        // 平滑移动到目标位置
        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);
    }
    
    // 在Scene视图中绘制边界线，方便调试
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(new Vector3(minX, -10, 0), new Vector3(minX, 10, 0));
        Gizmos.DrawLine(new Vector3(maxX, -10, 0), new Vector3(maxX, 10, 0));
        
        // 绘制边界标记
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(new Vector3(minX, 0, 0), 0.5f);
        Gizmos.DrawSphere(new Vector3(maxX, 0, 0), 0.5f);
    }
}
