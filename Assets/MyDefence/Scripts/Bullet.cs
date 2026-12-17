using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField, Min(0f)] private float moveSpeed = 10f;
    [SerializeField, Min(0)] private int attack = 50;

    private bool targetWasAssigned;

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        targetWasAssigned = newTarget != null;
    }

    private void Update()
    {
        if (target == null)
        {
            if (!targetWasAssigned)
            {
                Debug.LogError("Bullet target is not assigned.", this);
            }

            Destroy(gameObject);
            return;
        }

        Vector3 direction = target.position - transform.position;
        float remainingDistance = direction.magnitude;
        float distanceThisFrame = Mathf.Max(0f, moveSpeed) * Time.deltaTime;

        if (remainingDistance <= distanceThisFrame)
        {
            Debug.Log("Hit Target!!!", this);
            Enemy enemy = target.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(attack);
            }

            Destroy(gameObject);
            return;
        }

        transform.position += direction / remainingDistance * distanceThisFrame;
    }
}
