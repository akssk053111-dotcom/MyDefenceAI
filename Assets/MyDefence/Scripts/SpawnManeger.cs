using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 웨이브 스폰 매니저
// - 5초마다 웨이브 시작, n번째 웨이브에 Enemy n마리 (1 - 2 - 3 - 4 - 5 ...)
// - 화면 상단 TextMeshPro 텍스트에 다음 웨이브까지 카운트다운 표시
public class SpawnManeger : MonoBehaviour
{
    [Header("스폰")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform startPoint;
    [SerializeField] private Transform endPoint;
    [SerializeField, Min(0.1f)] private float waveInterval = 5f;   // 웨이브 간격(초)
    [SerializeField, Min(0f)] private float spawnDelay = 0.5f;     // 한 웨이브 안에서 적끼리 간격(초), 0이면 동시에

    [Header("UI")]
    [Tooltip("씬의 TextMeshPro 텍스트를 넣으세요. 비우면 화면 상단에 자동으로 만듭니다.")]
    [SerializeField] private TextMeshProUGUI countdownText;

    private int waveNumber = 0;

    private void Start()
    {
        if (enemyPrefab == null || startPoint == null || endPoint == null)
        {
            Debug.LogError("SpawnManeger: enemyPrefab, startPoint, endPoint를 모두 연결해야 합니다.", this);
            enabled = false;
            return;
        }

        if (countdownText == null && !CreateCountdownUI())
        {
            enabled = false;
            return;
        }

        StartCoroutine(RunWaves());
    }

    // 코루틴: 카운트다운 -> 웨이브 스폰 -> 반복
    private IEnumerator RunWaves()
    {
        while (true)
        {
            // 카운트다운 (5, 4, 3, 2, 1)
            float remaining = waveInterval;
            while (remaining > 0f)
            {
                countdownText.text = $"Wave {waveNumber + 1}  -  {Mathf.CeilToInt(remaining)}";
                yield return null;
                remaining -= Time.deltaTime;
            }

            waveNumber++;
            // 스폰은 별도 코루틴으로 돌려서, 스폰하는 동안에도 다음 카운트다운이 바로 시작되게 함
            StartCoroutine(SpawnWave(waveNumber));
        }
    }

    // n번째 웨이브: Enemy n마리를 spawnDelay 간격으로 생성
    private IEnumerator SpawnWave(int enemyCount)
    {
        Debug.Log($"Wave {waveNumber}: Enemy {enemyCount}마리 스폰");

        for (int i = 0; i < enemyCount; i++)
        {
            SpawnEnemy();

            if (spawnDelay > 0f && i < enemyCount - 1)
            {
                yield return new WaitForSeconds(spawnDelay);
            }
        }
    }

    private void SpawnEnemy()
    {
        GameObject enemyObject = Instantiate(enemyPrefab, startPoint.position, startPoint.rotation);

        if (!enemyObject.TryGetComponent(out Enemy enemy))
        {
            enemy = enemyObject.AddComponent<Enemy>();
        }
        enemy.Init(startPoint, endPoint);
    }

    // 텍스트를 연결하지 않았을 때만: 화면 상단 중앙에 TMP 텍스트 생성
    private bool CreateCountdownUI()
    {
        TMP_FontAsset font = TMP_Settings.defaultFontAsset;
        if (font == null)
        {
            Debug.LogError("TextMeshPro 기본 폰트가 없습니다. Window > TextMeshPro > Import TMP Essential Resources 를 실행하세요.", this);
            return false;
        }

        GameObject canvasObject = new GameObject("Wave Countdown Canvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        GameObject textObject = new GameObject("Wave Countdown", typeof(RectTransform));
        textObject.transform.SetParent(canvas.transform, false);

        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.5f, 1f);   // 화면 상단 중앙
        textRect.anchorMax = new Vector2(0.5f, 1f);
        textRect.pivot = new Vector2(0.5f, 1f);
        textRect.anchoredPosition = new Vector2(0f, -24f);
        textRect.sizeDelta = new Vector2(500f, 60f);

        countdownText = textObject.AddComponent<TextMeshProUGUI>();
        countdownText.font = font;
        countdownText.fontSize = 36f;
        countdownText.alignment = TextAlignmentOptions.Center;
        countdownText.color = Color.white;

        return true;
    }
}
