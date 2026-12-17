using System.Collections;
using TMPro;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Transform target;
    [SerializeField, Min(0.1f)] private float waveInterval = 5f;
    [SerializeField, Min(0f)] private float spawnInterval = 0.1f;
    [SerializeField] private TMP_Text countdownText;

    private int waveNumber = 1;
    private float timeUntilNextWave;

    private void Start()
    {
        if (enemyPrefab == null)
        {
            Debug.LogError("SpawnManager requires an Enemy prefab.", this);
            enabled = false;
            return;
        }

        if (target == null)
        {
            Debug.LogError("SpawnManager requires a Target transform.", this);
            enabled = false;
            return;
        }

        if (countdownText == null)
        {
            Debug.LogError("SpawnManager requires a countdown TextMeshPro reference.", this);
            enabled = false;
            return;
        }

        Transform origin = spawnPoint != null ? spawnPoint : transform;
        if ((origin.position - target.position).sqrMagnitude < 0.01f)
        {
            Debug.LogWarning("SpawnManager: Spawn Point와 Target이 같은 위치에 있어 Enemy가 생성 즉시 종점에 도착합니다. 위치를 확인하세요.", this);
        }

        waveInterval = Mathf.Max(0.1f, waveInterval);
        spawnInterval = Mathf.Max(0f, spawnInterval);
        StartCoroutine(SpawnWave(waveNumber));
        waveNumber++;
        timeUntilNextWave = waveInterval;
        UpdateCountdownText();
    }

    private void Update()
    {
        timeUntilNextWave -= Time.deltaTime;
        while (timeUntilNextWave <= 0f)
        {
            StartCoroutine(SpawnWave(waveNumber));
            waveNumber++;
            timeUntilNextWave += waveInterval;
        }

        UpdateCountdownText();
    }

    private IEnumerator SpawnWave(int enemiesInWave)
    {
        Debug.Log($"Wave {enemiesInWave} 시작: Enemy {enemiesInWave}마리 스폰");
        Transform origin = spawnPoint != null ? spawnPoint : transform;
        for (int i = 0; i < enemiesInWave; i++)
        {
            GameObject enemyObject = Instantiate(enemyPrefab, origin.position, origin.rotation);
            Enemy enemy = enemyObject.GetComponent<Enemy>();
            if (enemy == null)
            {
                Debug.LogError("The Enemy prefab must have an Enemy component.", enemyObject);
                Destroy(enemyObject);
            }
            else
            {
                enemy.SetTarget(target);
            }

            if (i < enemiesInWave - 1)
            {
                yield return new WaitForSeconds(spawnInterval);
            }
        }
    }

    private void UpdateCountdownText()
    {
        if (countdownText != null)
        {
            countdownText.text = $"Wave {waveNumber - 1}";
        }
    }

}
