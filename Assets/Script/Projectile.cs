using UnityEngine;

public enum ProjectileType
{
    Direct,
    Spiral,
    Homing
}

public class Projectile : MonoBehaviour
{
    [Header("基础属性")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float lifetime = 5f;
    [SerializeField] private int damage = 1;
    [SerializeField] private ProjectileType type = ProjectileType.Direct;
    [SerializeField] private GameObject hitEffectPrefab;

    [Header("螺旋属性")]
    [SerializeField] private float spiralSpeed = 10f;

    [Header("跟踪属性")]
    [SerializeField] private float homingForce = 2f;
    [SerializeField] private float homingDelay = 0.5f;

    private Rigidbody2D rb;
    private Transform target;
    private float spawnTime;
    private float spiralOffset = 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        spawnTime = Time.time;

        // 查找玩家作为默认目标（用于跟踪子弹）
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            target = player.transform;
        }

        // 为螺旋子弹设置随机偏移
        if (type == ProjectileType.Spiral)
        {
            spiralOffset = Random.Range(0f, Mathf.PI * 2f);
        }
    }

    private void Update()
    {
        // 检查生命周期
        if (Time.time - spawnTime > lifetime)
        {
            DestroyProjectile();
            return;
        }

        // 根据子弹类型执行不同的移动逻辑
        switch (type)
        {
            case ProjectileType.Direct:
                MoveDirect();
                break;
            case ProjectileType.Spiral:
                MoveSpiral();
                break;
            case ProjectileType.Homing:
                MoveHoming();
                break;
        }
    }

    private void MoveDirect()
    {
        // 直射子弹：保持初始方向匀速移动
        rb.velocity = transform.up * speed;
    }

    private void MoveSpiral()
    {
        //旋转角度
        transform.Rotate(0f, 0f, spiralSpeed * Time.deltaTime);

        //向前移动
        rb.velocity = transform.up * speed;

    }

    private void MoveHoming()
    {
        if (target == null) return;

        // 延迟跟踪，让子弹先直线飞行一段距离
        if (Time.time - spawnTime < homingDelay)
        {
            rb.velocity = transform.up * speed;
            return;
        }

        // 计算指向目标的方向
        Vector2 direction = (target.position - transform.position).normalized;

        // 应用跟踪力
        rb.AddForce(direction * homingForce, ForceMode2D.Force);

        // 限制最大速度
        if (rb.velocity.magnitude > speed)
        {
            rb.velocity = rb.velocity.normalized * speed;
        }

        // 旋转子弹使其面向移动方向
        float rotationAngle = Mathf.Atan2(rb.velocity.y, rb.velocity.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0f, 0f, rotationAngle);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 检测与玩家的碰撞
        if (collision.CompareTag("Player"))
        {
            // 这里可以添加伤害处理逻辑
            Debug.Log("玩家受到伤害: " + damage);

            // 显示击中效果
            ShowHitEffect();

            // 销毁子弹
            DestroyProjectile();
        }
        else
        {
            ShowHitEffect();
            DestroyProjectile();
        }
    }

    private void ShowHitEffect()
    {
        if (hitEffectPrefab != null)
        {
            Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
        }
    }

    private void DestroyProjectile()
    {
        Destroy(gameObject);
    }

    // 设置子弹属性的方法
    public void SetType(ProjectileType newType)
    {
        type = newType;
    }

    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
    }

    public void SetDamage(int newDamage)
    {
        damage = newDamage;
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    public void SetLifetime(float newLifetime)
    {
        lifetime = newLifetime;
    }

    public void SetSpiralProperties(float radius, float rotationSpeed)
    {
        transform.position += transform.up * radius;
        spiralSpeed = rotationSpeed;
    }

    public void SetHomingProperties(float force, float delay)
    {
        homingForce = force;
        homingDelay = delay;
    }
}
