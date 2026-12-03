
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class Tower : MonoBehaviour
{
    public float attackRange = 5f;
    public float fireRate = 1f;
    public GameObject projectilePrefab;
    public Transform firePoint;

    private float nextFireTime;
    private LineRenderer rangeCircle;

    void Start()
    {
        rangeCircle = GetComponent<LineRenderer>();

        rangeCircle.useWorldSpace = true;
        rangeCircle.loop = true;
        rangeCircle.startWidth = 0.06f;
        rangeCircle.endWidth = 0.06f;

        // Show tower range
        DrawRange();
    }

    void Update()
    {
        GameObject target = FindClosestEnemy();

        if (target != null && Time.time >= nextFireTime)
        {
            Shoot(target.transform);
            nextFireTime = Time.time + fireRate;
        }
    }

    GameObject FindClosestEnemy()
    {
        GameObject[] enemies =
            GameObject.FindGameObjectsWithTag("Enemy");

        GameObject closestEnemy = null;
        float closestDistance = attackRange;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(
                transform.position,
                enemy.transform.position
            );

            if (distance <= closestDistance)
            {
                closestDistance = distance;
                closestEnemy = enemy;
            }
        }

        return closestEnemy;
    }

    void Shoot(Transform target)
    {
        if (projectilePrefab == null || firePoint == null)
            return;

        GameObject bullet = Instantiate(
            projectilePrefab,
            firePoint.position,
            Quaternion.identity
        );

        TowerProjectile projectile =
            bullet.GetComponent<TowerProjectile>();

        if (projectile != null)
        {
            projectile.SetTarget(target);
        }
    }

    void DrawRange()
    {
        int segments = 60;

        rangeCircle.positionCount = segments;

        for (int i = 0; i < segments; i++)
        {
            float angle = i * Mathf.PI * 2f / segments;

            float x = Mathf.Cos(angle) * attackRange;
            float z = Mathf.Sin(angle) * attackRange;

            rangeCircle.SetPosition(
                i,
                transform.position + new Vector3(x, 0.15f, z)
            );
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
