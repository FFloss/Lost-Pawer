
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class Tower : MonoBehaviour
{
    [Header("Tower Information")]
    public int towerTypeId;
    public int currentTier = 1;
    public int maxTier = 3;

    [Header("Upgrade Costs")]
    public int[] upgradeCosts = { 100, 150 };

    [Header("Stats Per Tier")]
    public int[] damageByTier = { 25, 40, 60 };
    public float[] rangeByTier = { 5f, 6f, 7f };
    public float[] fireIntervalByTier = { 1f, 0.8f, 0.6f };

    [Header("Attack")]
    public GameObject projectilePrefab;
    public Transform firePoint;

    private LineRenderer rangeCircle;
    private float nextFireTime;


    [Header("Selling")]
    public int totalGoldSpent = 0;
    public float sellRefundPercent = 70f;

    [Header("Rotation")]
    public float rotationSpeed = 8f;
    public Transform rotatingPart;

    [Header("Sound Effects")]
    public AudioClip shootSFX;
    public AudioClip upgradeSFX;
    public AudioClip sellSFX;

    [Range(0f, 1f)]
    public float sfxVolume = 1f;

    public void SetPurchaseCost(int cost)
    {
        totalGoldSpent = cost;
    }

    public void Sell()
    {
        int refund = Mathf.FloorToInt(
            totalGoldSpent * sellRefundPercent / 100f
        );

        if (GoldManager.Instance != null)
        {
            GoldManager.Instance.AddGold(refund);
        }

        Debug.Log("Tower sold! Refund: " + refund);

        PlaySFX(sellSFX);
        Destroy(gameObject);
    }


    void RotateTowardsEnemy(Transform target)
    {
        if (target == null)
            return;

        Transform part = rotatingPart != null
            ? rotatingPart
            : transform;

        Vector3 direction = target.position - part.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        part.rotation = Quaternion.Slerp(
            part.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }



    public int CurrentDamage =>
        damageByTier[currentTier - 1];

    public float CurrentRange =>
        rangeByTier[currentTier - 1];

    public float CurrentFireInterval =>
        fireIntervalByTier[currentTier - 1];

    void Start()
    {
        rangeCircle = GetComponent<LineRenderer>();

        rangeCircle.useWorldSpace = true;
        rangeCircle.loop = true;
        rangeCircle.startWidth = 0.06f;
        rangeCircle.endWidth = 0.06f;

        DrawRange();
        ShowRange(false);
    }

    void PlaySFX(AudioClip clip)
    {
        if (clip != null)
        {
            AudioSource.PlayClipAtPoint(
                clip,
                transform.position,
                sfxVolume
            );
        }
    }
    void Update()
    {
        GameObject target = FindClosestEnemy();

        if (target != null)
        {
            RotateTowardsEnemy(target.transform);

            if (Time.time >= nextFireTime)
            {
                Shoot(target.transform);
                nextFireTime =
                    Time.time + CurrentFireInterval;
            }
        }
    }


    GameObject FindClosestEnemy()
    {
        GameObject[] enemies =
            GameObject.FindGameObjectsWithTag("Enemy");

        GameObject closest = null;
        float closestDistance = CurrentRange;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(
                transform.position,
                enemy.transform.position
            );

            if (distance <= closestDistance)
            {
                closestDistance = distance;
                closest = enemy;
            }
        }

        return closest;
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
            projectile.SetTarget(target, CurrentDamage);
        }
        PlaySFX(shootSFX);
    }

    public void Upgrade()
    {
        if (currentTier >= maxTier)
        {
            Debug.Log("Tower is already max tier!");
            return;
        }

        int cost = upgradeCosts[currentTier - 1];

        if (!GoldManager.Instance.SpendGold(cost))
        {
            Debug.Log("Not enough gold!");
            return;
        }

        totalGoldSpent += cost;

        currentTier++;

        DrawRange();

        Debug.Log("Tower upgraded to Tier " + currentTier);
        PlaySFX(upgradeSFX);
    }

    public int GetNextUpgradeCost()
    {
        if (currentTier >= maxTier)
            return 0;

        return upgradeCosts[currentTier - 1];
    }


    public void ShowRange(bool show)
    {
        if (rangeCircle != null)
        {
            rangeCircle.enabled = show;
        }
    }

    void DrawRange()
    {
        int segments = 60;

        rangeCircle.positionCount = segments;

        for (int i = 0; i < segments; i++)
        {
            float angle = i * Mathf.PI * 2f / segments;

            float x = Mathf.Cos(angle) * CurrentRange;
            float z = Mathf.Sin(angle) * CurrentRange;

            rangeCircle.SetPosition(
                i,
                transform.position +
                new Vector3(x, 0.15f, z)
            );
        }
    }
}
