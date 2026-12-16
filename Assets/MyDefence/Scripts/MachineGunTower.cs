using UnityEngine;

// 머신건 타워
// - 공격 범위(7) 안에서 가장 가까운 Enemy(Tag "Enemy")를 타겟으로 설정
// - 터렛 헤드가 타겟 방향으로 회전 (Quaternion / Euler)
// - 씬 뷰에서 Gizmos로 공격 범위 표시
public class MachineGunTower : MonoBehaviour
{
    [Header("터렛")]
    [SerializeField] private Transform turretHead;                 // 회전시킬 머리 (비우면 이름으로 찾음)
    [SerializeField, Min(0f)] private float rotationSpeed = 360f;  // 초당 회전 각도

    [Header("공격")]
    [SerializeField, Min(0f)] private float attackRange = 7f;
    [SerializeField, Min(0.05f)] private float searchInterval = 0.2f; // 타겟 검색 주기(초)
    [SerializeField] private string enemyTag = "Enemy";

    private Transform target;

    private void Awake()
    {
        if (turretHead == null)
        {
            turretHead = transform.Find("Turret_MachineGun_L01");
        }

        if (turretHead == null)
        {
            Debug.LogError("MachineGunTower: turretHead를 연결하세요.", this);
            enabled = false;
        }
    }

    private void Start()
    {
        // FindGameObjectsWithTag는 비용이 커서 매 프레임 대신 일정 주기로 검색
        InvokeRepeating(nameof(UpdateTarget), 0f, searchInterval);
    }

    private void Update()
    {
        // 타겟이 파괴됐거나 범위를 벗어나면 즉시 해제
        if (target != null && (target.position - transform.position).sqrMagnitude > attackRange * attackRange)
        {
            target = null;
        }

        RotateTurretToTarget();
    }

    // 맵 위의 모든 Enemy 중 가장 가까운 적을 찾아 타겟으로 설정 (범위 밖이면 타겟 없음)
    private void UpdateTarget()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag(enemyTag);

        Transform closest = null;
        float closestDistance = float.MaxValue;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(transform.position, enemy.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = enemy.transform;
            }
        }

        target = (closest != null && closestDistance <= attackRange) ? closest : null;
    }

    private void RotateTurretToTarget()
    {
        if (target == null) return;

        // 수평(y축)으로만 회전
        Vector3 direction = target.position - turretHead.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f) return;

        Quaternion lookRotation = Quaternion.LookRotation(direction);
        Vector3 euler = lookRotation.eulerAngles;
        Quaternion targetRotation = Quaternion.Euler(0f, euler.y, 0f);

        turretHead.rotation = Quaternion.RotateTowards(
            turretHead.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime);
    }

    // 타워를 선택하면 씬 뷰에 공격 범위와 현재 타겟 표시
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        if (target != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(turretHead != null ? turretHead.position : transform.position, target.position);
        }
    }
}
