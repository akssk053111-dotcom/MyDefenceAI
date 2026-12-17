using UnityEngine;

public class MachineGunTower : MonoBehaviour
{
    [SerializeField, Min(0f)] private float attackRange = 7f;
    [SerializeField] private Transform turretHead;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField, Min(0.05f)] private float fireInterval = 1f;
    [SerializeField, Min(0f)] private float rotationSpeed = 360f;

    private Transform currentTarget;
    private float nextShotTime;
    private bool missingBulletPrefabReported;

    private void Update()
    {
        FindClosestEnemy();
        RotateTurretHead();
        ShootAtTarget();
    }

    private void FindClosestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        float range = Mathf.Max(0f, attackRange);
        float rangeSquared = range * range;
        float closestDistanceSquared = float.PositiveInfinity;
        currentTarget = null;

        foreach (GameObject enemy in enemies)
        {
            float distanceSquared = (enemy.transform.position - transform.position).sqrMagnitude;
            if (distanceSquared <= rangeSquared && distanceSquared < closestDistanceSquared)
            {
                closestDistanceSquared = distanceSquared;
                currentTarget = enemy.transform;
            }
        }
    }

    private void ShootAtTarget()
    {
        if (currentTarget == null || Time.time < nextShotTime)
        {
            return;
        }

        if (bulletPrefab == null)
        {
            if (!missingBulletPrefabReported)
            {
                Debug.LogError("MachineGunTower requires a Bullet prefab.", this);
                missingBulletPrefabReported = true;
            }

            return;
        }

        Transform launchPoint = firePoint != null ? firePoint : turretHead;
        if (launchPoint == null)
        {
            Debug.LogError("MachineGunTower requires a Fire Point or Turret Head.", this);
            return;
        }

        GameObject bulletObject = Instantiate(bulletPrefab, launchPoint.position, launchPoint.rotation);
        Bullet bullet = bulletObject.GetComponent<Bullet>();
        if (bullet == null)
        {
            Debug.LogError("The Bullet prefab must have a Bullet component.", bulletObject);
            Destroy(bulletObject);
            return;
        }

        bullet.SetTarget(currentTarget);
        nextShotTime = Time.time + Mathf.Max(0.05f, fireInterval);
    }

    private void RotateTurretHead()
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
            rotationSpeed * Time.deltaTime);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, Mathf.Max(0f, attackRange));
    }
}
