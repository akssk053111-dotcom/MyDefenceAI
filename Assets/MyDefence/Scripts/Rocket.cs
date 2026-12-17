using UnityEngine;

public class Rocket : MonoBehaviour
{
    [SerializeField, Min(0f)] private float moveSpeed = 50f;
    [SerializeField, Min(0f)] private float explosionRadius = 3.5f;
    [SerializeField, Min(0f)] private float impactDistance = 0.5f;
    [SerializeField, Min(0)] private int attack = 50;

    private Transform target;
    private Vector3 lastTargetPosition;
    private bool targetWasAssigned;

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        targetWasAssigned = newTarget != null;
        if (newTarget != null)
        {
            lastTargetPosition = newTarget.position;
        }
    }

    private void Update()
    {
        if (!targetWasAssigned)
        {
            Debug.LogError("Rocket target was not assigned.", this);
            Destroy(gameObject);
            return;
        }

        // 타겟이 먼저 죽어도 마지막 위치까지 날아가서 폭발한다.
        if (target != null)
        {
            lastTargetPosition = target.position;
        }

        Vector3 direction = lastTargetPosition - transform.position;
        float remainingDistance = direction.magnitude;
        float distanceThisFrame = Mathf.Max(0f, moveSpeed) * Time.deltaTime;
        float hitDistance = distanceThisFrame + Mathf.Max(0f, impactDistance);

        if (remainingDistance <= hitDistance)
        {
            transform.position = lastTargetPosition;
            Explode();
            return;
        }

        transform.position += direction / remainingDistance * distanceThisFrame;
        if (direction.sqrMagnitude > Mathf.Epsilon)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    private void Explode()
    {
        float radius = Mathf.Max(0f, explosionRadius);
        float radiusSquared = radius * radius;
        GameObject targetObject = target != null ? target.gameObject : null;
        int enemiesHit = 0;

        // 직접 맞은 타겟
        if (targetObject != null && DamageEnemy(targetObject))
        {
            enemiesHit++;
        }

        // 폭발 범위 안에 있는 다른 Enemy
        foreach (GameObject enemy in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            if (enemy == targetObject)
            {
                continue;
            }

            if ((enemy.transform.position - transform.position).sqrMagnitude <= radiusSquared && DamageEnemy(enemy))
            {
                enemiesHit++;
            }
        }

        Debug.Log($"Rocket impact: {enemiesHit} enemy/enemies hit for {attack} damage.", this);
        Destroy(gameObject);
    }

    private bool DamageEnemy(GameObject enemyObject)
    {
        Enemy enemy = enemyObject.GetComponent<Enemy>();
        if (enemy == null)
        {
            return false;
        }

        enemy.TakeDamage(attack);
        return true;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.35f, 0f, 1f);
        Gizmos.DrawWireSphere(transform.position, Mathf.Max(0f, explosionRadius));
    }
}
