using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("경로")]
    [SerializeField] private Transform startPoint;   // 시작지점 (비우면 현재 위치에서 출발)
    [SerializeField] private Transform target;       // 종점

    [Header("이동")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float arriveDistance = 0.05f; // 이 거리 안이면 도착으로 판정

    private bool isArrived = false;

    private void Start()
    {
        // 시작지점이 지정돼 있으면 그 위치에서 출발
        if (startPoint != null)
        {
            transform.position = startPoint.position;
        }
    }

    private void Update()
    {
        if (isArrived || target == null) return;

        // 2. 종점(Target)까지 이동
        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            moveSpeed * Time.deltaTime
        );

        // 2. 도착 판정
        if (Vector3.Distance(transform.position, target.position) <= arriveDistance)
        {
            OnArrived();
        }
    }

    // 3. 종점 도착 처리
    private void OnArrived()
    {
        isArrived = true; // 중복 호출 방지
        Debug.Log("종점 도착!!!!");
        Destroy(gameObject);
    }

    // 스포너에서 생성할 때 경로를 넘겨주는 용도
    public void Init(Transform start, Transform end)
    {
        startPoint = start;
        target = end;
        if (startPoint != null) transform.position = startPoint.position;
    }
}