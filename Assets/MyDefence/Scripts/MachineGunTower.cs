using UnityEngine;

public class MachineGunTower : MonoBehaviour
{
    [SerializeField] private Transform turretHead;
    [SerializeField, Min(0f)] private float attackRange = 7f;
    [SerializeField, Min(0f)] private float rotationSpeed = 180f;

    private Transform target;

    private void Awake()
    {
        if (turretHead == null)
        {
            turretHead = transform.Find("Turret_MachineGun_L01");
        }

        if (turretHead == null)
        {
            Debug.LogError("MachineGunTower requires a turret head Transform.", this);
            enabled = false;
        }
    }

    private void Update()
    {
        FindClosestEnemy();
        RotateTurretToTarget();
    }

    private void FindClosestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        float closestDistanceSqr = attackRange * attackRange;
        target = null;

        foreach (GameObject enemy in enemies)
        {
            float distanceSqr = (enemy.transform.position - transform.position).sqrMagnitude;
            if (distanceSqr < closestDistanceSqr)
            {
                closestDistanceSqr = distanceSqr;
                target = enemy.transform;
            }
        }
    }

    private void RotateTurretToTarget()
    {
        if (target == null)
        {
            return;
        }

        Vector3 direction = target.position - turretHead.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < Mathf.Epsilon)
        {
            return;
        }

        float targetYaw = Quaternion.LookRotation(direction).eulerAngles.y;
        Quaternion targetRotation = Quaternion.Euler(0f, targetYaw, 0f);
        turretHead.rotation = Quaternion.RotateTowards(
            turretHead.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
