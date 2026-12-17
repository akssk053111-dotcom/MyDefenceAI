using UnityEngine;

public class Rocket : MonoBehaviour
{
    [SerializeField, Min(0f)] private float moveSpeed = 50f;
    [SerializeField, Min(0f)] private float explosionRadius = 3.5f;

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

        if (target != null)
        {
            lastTargetPosition = target.position;
        }

        Vector3 direction = lastTargetPosition - transform.position;
        float remainingDistance = direction.magnitude;
        float distanceThisFrame = Mathf.Max(0f, moveSpeed) * Time.deltaTime;

        if (remainingDistance <= distanceThisFrame || remainingDistance <= Mathf.Epsilon)
        {
            Explode();
            return;
        }

        transform.position += direction / remainingDistance * distanceThisFrame;
        transform.rotation = Quaternion.LookRotation(direction);
    }

    private void Explode()
    {
        Debug.Log("Rocket hit!", this);
        float radius = Mathf.Max(0f, explosionRadius);
        float radiusSquared = radius * radius;

        foreach (GameObject enemy in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            if ((enemy.transform.position - transform.position).sqrMagnitude <= radiusSquared)
            {
                Destroy(enemy);
            }
        }

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.35f, 0f, 1f);
        Gizmos.DrawWireSphere(transform.position, Mathf.Max(0f, explosionRadius));
    }
}
