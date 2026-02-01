using UnityEngine;
using System.Collections;

public class BulletProjector : MonoBehaviour
{
    [Header("子弹预设")]
    [SerializeField] private GameObject projectilePrefab;

    [Header("发射属性")]
    [SerializeField] private float fireRate = 0.5f;
    [SerializeField] private float projectileSpeed = 10f;
    [SerializeField] private int projectileDamage = 1;

    [Header("螺旋属性")]
    [SerializeField] private float spiralSpeed = 10f;
    [SerializeField] private float spiralRadius = 0.5f;

    [Header("跟踪属性")]
    [SerializeField] private float homingForce = 2f;
    [SerializeField] private float homingDelay = 0.5f;

    private Transform target;

    private void Awake()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) target = player.transform;
    }

    public void FireDirect(Vector2 direction)
    {
        FireProjectile(ProjectileType.Direct, direction.normalized);
    }

    public void FireSpiral(Vector2 baseDirection, int count, float spiralDelay = 0.1f)
    {
        StartCoroutine(SpiralCoroutine(baseDirection.normalized, count, spiralDelay));
    }

    private IEnumerator SpiralCoroutine(Vector2 baseDirection, int count, float spiralDelay)
    {
        float angle = 0f;
        float angleStep = 360f / Mathf.Max(1, count);

        for (int i = 0; i < count; i++)
        {
            Vector2 dir = baseDirection.Rotate(angle);
            Projectile p = FireProjectile(ProjectileType.Spiral, dir);

            if (p != null)
                p.SetSpiralProperties(spiralRadius, spiralSpeed);

            angle += angleStep;
            yield return new WaitForSeconds(spiralDelay);
        }
    }

    public void FireHoming(int count, float delay = 0.2f)
    {
        StartCoroutine(HomingCoroutine(count, delay));
    }

    private IEnumerator HomingCoroutine(int count, float delay)
    {
        for (int i = 0; i < count; i++)
        {
            float randomAngle = Random.Range(0f, 360f);
            Vector2 dir = randomAngle.ToVector2();

            Projectile p = FireProjectile(ProjectileType.Homing, dir);
            if (p != null)
                p.SetHomingProperties(homingForce, homingDelay);

            yield return new WaitForSeconds(delay);
        }
    }

    private Projectile FireProjectile(ProjectileType type, Vector2 direction)
    {
        if (projectilePrefab == null)
        {
            Debug.LogError("Projectile prefab is not assigned!");
            return null;
        }

        // 通过rotation让transform.up指向direction（恢复你原先的方向逻辑）
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        Quaternion rotation = Quaternion.Euler(0f, 0f, angle);

        GameObject go = Instantiate(projectilePrefab, transform.position, rotation);
        Projectile p = go.GetComponent<Projectile>();

        if (p != null)
        {
            p.SetType(type);
            p.SetSpeed(projectileSpeed);
            p.SetDamage(projectileDamage);

            if (type == ProjectileType.Spiral)
                p.SetSpiralProperties(spiralRadius, spiralSpeed);
            else if (type == ProjectileType.Homing)
                p.SetHomingProperties(homingForce, homingDelay);
        }

        return p;
    }

    // setters
    public void SetProjectilePrefab(GameObject prefab) => projectilePrefab = prefab;
    public void SetFireRate(float rate) => fireRate = rate;
    public void SetProjectileSpeed(float speed) => projectileSpeed = speed;
    public void SetProjectileDamage(int damage) => projectileDamage = damage;
    public void SetTarget(Transform newTarget) => target = newTarget;
}

// 扩展方法类
public static class Vector2Extensions
{
    public static Vector2 ToVector2(this float angle)
    {
        float radians = angle * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
    }

    public static Vector2 Rotate(this Vector2 vector, float angle)
    {
        float radians = angle * Mathf.Deg2Rad;
        float cos = Mathf.Cos(radians);
        float sin = Mathf.Sin(radians);

        return new Vector2(
            vector.x * cos - vector.y * sin,
            vector.x * sin + vector.y * cos
        );
    }
}
