using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target; // 要跟随的目标（玩家）
    [SerializeField] private float smoothSpeed = 0.02f; // 平滑跟随的速度
    [SerializeField] private Vector3 offset; // 摄像机与目标之间的偏移量
    [SerializeField] private bool clampY = true; // 是否限制Y轴移动
    [SerializeField] private float minY = 0f; // Y轴最小位置
    [SerializeField] private float maxY = 10f; // Y轴最大位置
    private Transform MainCameraTransform;


    public static CameraFollow Create(Transform target, Vector3 offset)
    {
        var cameraFollow = new GameObject("CameraFollow").AddComponent<CameraFollow>();
        cameraFollow.offset = offset;
        cameraFollow.transform.position = target.position + offset;
        cameraFollow.target = target;
        return cameraFollow;
    }


    private void OnEnable()
    {
        if (Camera.main != null)
        {
            MainCameraTransform = Camera.main.transform;
        }
        else
        {
            Debug.LogError("CameraFollow: 主摄像机未找到！请确保场景中存在主摄像机。");
        }
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            Debug.LogWarning("CameraFollow: 目标未设置，请在Inspector中指定要跟随的目标！");
            return;
        }

        // 计算目标位置
        Vector3 desiredPosition = target.position + offset;

        // 限制Y轴移动
        if (clampY)
        {
            desiredPosition.y = Mathf.Clamp(desiredPosition.y, minY, maxY);
        }

        // 平滑跟随
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        // 更新摄像机位置
        transform.position = smoothedPosition;

        if (MainCameraTransform != null)
        {
            MainCameraTransform.position = smoothedPosition;
        }
    }
}
