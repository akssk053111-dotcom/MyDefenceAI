using UnityEngine;

public class RocketTower : MonoBehaviour
{
    [SerializeField, Min(0f)] private float attackRange = 12f;
    [SerializeField] private Transform turretHead;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject rocketPrefab;
    [SerializeField, Min(0f)] private float rotationSpeed = 360f;
    [SerializeField, Min(0.1f)] private float fireInterval = 4f;

    private Transform currentTarget;
    private float nextFireTime;
    private bool missingRocketPrefabReported;

    private void Update()
    {
        FindClosestEnemy();
        RotateTurret();
        FireRocket();
    }

    private void FindClosestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        float range = Mathf.Min(12f, Mathf.Max(0f, attackRange));
        float rangeSquared = range * range;
        float closestDistanceSquared = rangeSquared;
        currentTarget = null;

        foreach (GameObject enemy in enemies)
        {
            Vector3 offset = enemy.transform.position - transform.position;
            offset.y = 0f;
            float distanceSquared = offset.sqrMagnitude;
            if (distanceSquared <= closestDistanceSquared)
            {
                closestDistanceSquared = distanceSquared;
                currentTarget = enemy.transform;
            }
        }
    }

    private void RotateTurret()
    {
        if (turretHead == null || currentTarget == null)
        {
            return;
        }

        Vector3 direction = currentTarget.position - turretHead.position;
        direction.y = 0f;
        if (direction.sqrMagnitude <= Mathf.Epsilon)
        {
            return;
        }

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        turretHead.rotation = Quaternion.RotateTowards(
            turretHead.rotation,
            targetRotation,
            Mathf.Max(0f, rotationSpeed) * Time.deltaTime);
    }

    private void FireRocket()
    {
        if (currentTarget == null || Time.time < nextFireTime)
        {
            return;
        }

        if (rocketPrefab == null)
        {
            if (!missingRocketPrefabReported)
            {
                Debug.LogError("RocketTower requires a Rocket prefab.", this);
                missingRocketPrefabReported = true;
            }

            return;
        }

        if (firePoint == null)
        {
            Debug.LogError("RocketTower requires a Fire Point transform.", this);
            return;
        }

        GameObject rocketObject = Instantiate(rocketPrefab, firePoint.position, firePoint.rotation);
        Rocket_Projectile rocket = rocketObject.GetComponent<Rocket_Projectile>();
        if (rocket == null)
        {
            Debug.LogError("The Rocket projectile prefab must have a Rocket_Projectile component.", rocketObject);
            Destroy(rocketObject);
            return;
        }

        rocket.SetTarget(currentTarget);
        Debug.Log($"Rocket launched at {currentTarget.name}.", rocketObject);
        nextFireTime = Time.time + Mathf.Max(0.1f, fireInterval);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, Mathf.Min(12f, Mathf.Max(0f, attackRange)));
    }
}
