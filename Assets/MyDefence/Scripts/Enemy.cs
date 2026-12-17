using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField, Min(0f)] private float moveSpeed = 2f;

    private bool missingTargetReported;

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        missingTargetReported = false;
    }

    private void Start()
    {
        // 씬에 직접 배치한 Enemy처럼 target이 비어 있으면 종점을 자동으로 찾는다.
        if (target == null)
        {
            target = FindEndPoint();
        }
    }

    private static Transform FindEndPoint()
    {
        GameObject end = GameObject.FindWithTag("Finish");
        if (end == null)
        {
            end = GameObject.Find("End");
        }

        return end != null ? end.transform : null;
    }

    private void Update()
    {
        if (target == null)
        {
            if (!missingTargetReported)
            {
                Debug.LogError("Enemy target is not assigned.", this);
                missingTargetReported = true;
            }

            return;
        }

        missingTargetReported = false;
        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            Mathf.Max(0f, moveSpeed) * Time.deltaTime);

        if ((transform.position - target.position).sqrMagnitude <= 0.0001f)
        {
            Debug.Log("종점 도착!!!!");
            Destroy(gameObject);
        }
    }
}


/*


성능이 좋은 컴 (PC1)
10프레임 - 1초에 10만큼 이동 (시간(Time.deltaTime)을 고려하지 않을경우)

성능이 좋은 컴 (PC2)
2프레임 - 1초에 2만큼 이동 (시간(Time.deltaTime)을 고려하지 않을경우)


1초 10만큼 이동

성능이 좋은 컴 (PC1)
Time.deltaTime  : 0.1f
this.transform.position += new Vector3(0f, 0f, 1f) * Time.deltaTime * 10; //1씩 증가
this.transform.position += new Vector3(0f, 0f, 1f) * Time.deltaTime * 10; // 1씩 증가
this.transform.position += new Vector3(0f, 0f, 1f) * Time.deltaTime * 10; // 1씩 증가
this.transform.position += new Vector3(0f, 0f, 1f) * Time.deltaTime * 10; // 1씩 증가
this.transform.position += new Vector3(0f, 0f, 1f) * Time.deltaTime * 10; // 1씩 증가
this.transform.position += new Vector3(0f, 0f, 1f) * Time.deltaTime * 10; // 1씩 증가
this.transform.position += new Vector3(0f, 0f, 1f) * Time.deltaTime * 10; // 1씩 증가
this.transform.position += new Vector3(0f, 0f, 1f) * Time.deltaTime * 10; // 1씩 증가
this.transform.position += new Vector3(0f, 0f, 1f) * Time.deltaTime * 10; // 1씩 증가
this.transform.position += new Vector3(0f, 0f, 1f) * Time.deltaTime * 10; // 1씩 증가


성능이 나쁜 컴 (PC2)
Time.deltaTime  : 0.5f
this.transform.position += new Vector3(0f, 0f, 1f) * Time.deltaTime * 10; // 5
this.transform.position += new Vector3(0f, 0f, 1f) * Time.deltaTime * 10; // 5



*/