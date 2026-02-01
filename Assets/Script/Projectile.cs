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
    [SerializeField] private float speed = 15f;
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

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        spawnTime = Time.time;

        //***speed这里统一设置成15了
        SetSpeed(15);

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) target = player.transform;
    }

    private void Update()
    {
         if (IsBelowScreen())
        {
            DestroyProjectile();
            return;
        }

        if (Time.time - spawnTime > lifetime)
    {
        DestroyProjectile();
        return;
    }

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

    private bool IsBelowScreen()
{
    Camera cam = Camera.main;
    if (cam == null) return false;

    float bottomY = cam.transform.position.y - cam.orthographicSize;

    // extraMargin：让子弹飞出屏幕再销毁
    float extraMargin = 2f;

    return transform.position.y < bottomY - extraMargin;
}

    private void MoveDirect()
    {
        rb.velocity = transform.up * speed;
    }

    private void MoveSpiral()
    {
        transform.Rotate(0f, 0f, spiralSpeed * Time.deltaTime);
        rb.velocity = transform.up * speed;
    }

    private void MoveHoming()
    {
        if (target == null)
        {
            rb.velocity = transform.up * speed;
            return;
        }

        if (Time.time - spawnTime < homingDelay)
        {
            rb.velocity = transform.up * speed;
            return;
        }

        Vector2 direction = (target.position - transform.position).normalized;
        rb.AddForce(direction * homingForce, ForceMode2D.Force);

        if (rb.velocity.magnitude > speed)
            rb.velocity = rb.velocity.normalized * speed;

        float rotationAngle = Mathf.Atan2(rb.velocity.y, rb.velocity.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0f, 0f, rotationAngle);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("玩家受到伤害: " + damage);
        }

        ShowHitEffect();
        DestroyProjectile();
    }

    private void ShowHitEffect()
    {
        if (hitEffectPrefab != null)
            Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
    }

    private void DestroyProjectile()
    {
        Destroy(gameObject);
    }

    // setters
    public void SetType(ProjectileType newType) => type = newType;
    public void SetSpeed(float newSpeed) => speed = newSpeed;
    public void SetDamage(int newDamage) => damage = newDamage;
    public void SetTarget(Transform newTarget) => target = newTarget;
    public void SetLifetime(float newLifetime) => lifetime = newLifetime;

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
