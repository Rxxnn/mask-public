using UnityEngine;
using System.Collections;

public class Projector : MonoBehaviour
{
    [Header("子弹预设")]
    [SerializeField] private GameObject projectilePrefab;

    [Header("发射属性")]
    [SerializeField] private float fireRate = 0.5f;
    [SerializeField] private float projectileSpeed = 5f;
    [SerializeField] private int projectileDamage = 1;

    [Header("螺旋属性")]
    [SerializeField] private float spiralSpeed = 10f;
    [SerializeField] private float spiralRadius = 0.5f;

    [Header("跟踪属性")]
    [SerializeField] private float homingForce = 2f;
    [SerializeField] private float homingDelay = 0.5f;

    private Transform target;
    private bool isFiring = false;

    private void Awake()
    {
        // 查找玩家作为默认目标
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            target = player.transform;
        }
    }

    // 直射弹幕：向指定方向发射单个子弹
    public void FireDirect(Vector2 direction)
    {
        FireProjectile(ProjectileType.Direct, direction);
    }

    // 扇形弹幕：向多个方向发射子弹
    public void FireSpread(Vector2 centerDirection, int count, float angleSpread)
    {
        float angleStep = angleSpread / (count - 1);
        float startAngle = centerDirection.Angle() - angleSpread / 2;

        for (int i = 0; i < count; i++)
        {
            float currentAngle = startAngle + angleStep * i;
            Vector2 direction = currentAngle.ToVector2();
            FireProjectile(ProjectileType.Direct, direction);
        }
    }

    // 螺旋弹幕：围绕中心点螺旋发射子弹
    public void FireSpiral(Vector2 baseDirection, int count, float spiralDelay = 0.1f)
    {
        StartCoroutine(SpiralCoroutine(baseDirection, count, spiralDelay));
    }

    private IEnumerator SpiralCoroutine(Vector2 baseDirection, int count, float spiralDelay)
    {
        float angle = 0f;
        float angleStep = 360f / count;

        for (int i = 0; i < count; i++)
        {
            Vector2 direction = baseDirection.Rotate(angle);
            Projectile projectile = FireProjectile(ProjectileType.Spiral, direction);


            if (projectile != null)
            {
                projectile.SetSpiralProperties(spiralRadius, spiralSpeed);
            }

            angle += angleStep;
            yield return new WaitForSeconds(spiralDelay);
        }
    }

    // 环形弹幕：同时向多个方向发射子弹，形成环形
    public void FireRing(int count, float radius = 0f)
    {
        float angleStep = 360f / count;

        for (int i = 0; i < count; i++)
        {
            float angle = angleStep * i;
            Vector2 direction = angle.ToVector2();

            Projectile projectile = FireProjectile(ProjectileType.Direct, direction);

            // 如果设置了半径，将子弹从发射点偏移一定距离
            if (radius > 0f && projectile != null)
            {
                Vector2 offset = direction * radius;
                projectile.transform.position += new Vector3(offset.x, offset.y, 0f);
            }
        }
    }

    // 跟踪弹幕：发射跟踪玩家的子弹
    public void FireHoming(int count, float delay = 0.2f)
    {
        StartCoroutine(HomingCoroutine(count, delay));
    }

    private IEnumerator HomingCoroutine(int count, float delay)
    {
        for (int i = 0; i < count; i++)
        {
            // 向随机方向发射，然后开始跟踪
            float randomAngle = Random.Range(0f, 360f);
            Vector2 direction = randomAngle.ToVector2();

            Projectile projectile = FireProjectile(ProjectileType.Homing, direction);

            if (projectile != null)
            {
                projectile.SetHomingProperties(homingForce, homingDelay);
            }

            yield return new WaitForSeconds(delay);
        }
    }

    // 组合弹幕：同时发射多种类型的弹幕
    public void FireCombination()
    {
        // 示例组合：环形弹幕 + 跟踪弹幕
        FireRing(8);
        StartCoroutine(DelayedFireHoming(1.0f, 4));
    }

    private IEnumerator DelayedFireHoming(float delay, int count)
    {
        yield return new WaitForSeconds(delay);
        FireHoming(count);
    }

    // 连续发射弹幕（用于Boss持续攻击）
    public void StartContinuousFire(ProjectileType type, float duration)
    {
        if (!isFiring)
        {
            isFiring = true;
            StartCoroutine(ContinuousFireCoroutine(type, duration));
        }
    }

    private IEnumerator ContinuousFireCoroutine(ProjectileType type, float duration)
    {
        float startTime = Time.time;

        while (Time.time - startTime < duration)
        {
            Vector2 direction = Vector2.down; // 默认向下发射

            if (type == ProjectileType.Homing && target != null)
            {
                direction = (target.position - transform.position).normalized;
            }

            FireProjectile(type, direction);
            yield return new WaitForSeconds(fireRate);
        }

        isFiring = false;
    }

    // 内部方法：实际生成子弹
    private Projectile FireProjectile(ProjectileType type, Vector2 direction)
    {
        if (projectilePrefab == null)
        {
            Debug.LogError("Projectile prefab is not assigned!");
            return null;
        }

        // 计算旋转角度
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        Quaternion rotation = Quaternion.Euler(0f, 0f, angle);

        // 生成子弹
        GameObject projectileGO = Instantiate(projectilePrefab, transform.position, rotation);
        Projectile projectile = projectileGO.GetComponent<Projectile>();

        if (projectile != null)
        {
            // 设置子弹属性
            projectile.SetType(type);
            projectile.SetSpeed(projectileSpeed);
            projectile.SetDamage(projectileDamage);

            // 根据类型设置额外属性
            if (type == ProjectileType.Spiral)
            {
                projectile.SetSpiralProperties(spiralRadius, spiralSpeed);
            }
            else if (type == ProjectileType.Homing)
            {
                projectile.SetHomingProperties(homingForce, homingDelay);
            }
        }

        return projectile;
    }

    // 设置方法
    public void SetProjectilePrefab(GameObject prefab)
    {
        projectilePrefab = prefab;
    }

    public void SetFireRate(float rate)
    {
        fireRate = rate;
    }

    public void SetProjectileSpeed(float speed)
    {
        projectileSpeed = speed;
    }

    public void SetProjectileDamage(int damage)
    {
        projectileDamage = damage;
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}

// 扩展方法类
public static class Vector2Extensions
{
    // 将Vector2转换为角度（度）
    public static float Angle(this Vector2 vector)
    {
        return Mathf.Atan2(vector.y, vector.x) * Mathf.Rad2Deg;
    }

    // 将角度转换为单位向量
    public static Vector2 ToVector2(this float angle)
    {
        float radians = angle * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
    }

    // 旋转向量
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
