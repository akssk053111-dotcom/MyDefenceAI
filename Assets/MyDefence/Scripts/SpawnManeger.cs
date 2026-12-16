
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SpawnManeger : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform startPoint;
    [SerializeField] private Transform endPoint;
    [SerializeField, Min(0.1f)] private float waveInterval = 5f;

    private TextMeshProUGUI countdownText;
    private int waveNumber = 1;
    private int displayedSeconds = -1;

    private void Start()
    {
        if (enemyPrefab == null || startPoint == null || endPoint == null)
        {
            Debug.LogError("SpawnManeger requires an enemy prefab, start point, and end point.", this);
            enabled = false;
            return;
        }

        if (waveInterval <= 0f)
        {
            Debug.LogError("Wave interval must be greater than zero.", this);
            enabled = false;
            return;
        }

        if (!CreateCountdownUI())
        {
            enabled = false;
            return;
        }

        StartCoroutine(RunWaves());
    }

    private IEnumerator RunWaves()
    {
        while (true)
        {
            float remaining = waveInterval;
            while (remaining > 0f)
            {
                int seconds = Mathf.CeilToInt(remaining);
                if (seconds != displayedSeconds)
                {
                    countdownText.text = $"Next wave in: {seconds}";
                    displayedSeconds = seconds;
                }

                yield return null;
                remaining -= Time.deltaTime;
            }

            SpawnWave(waveNumber);
            waveNumber++;
        }
    }

    private void SpawnWave(int enemyCount)
    {
        for (int i = 0; i < enemyCount; i++)
        {
            GameObject enemyObject = Instantiate(enemyPrefab, startPoint.position, startPoint.rotation);
            Enemy enemy = enemyObject.GetComponent<Enemy>();
            if (enemy == null)
            {
                enemy = enemyObject.AddComponent<Enemy>();
            }

            enemy.Init(startPoint, endPoint);
        }
    }

    private bool CreateCountdownUI()
    {
        TMP_FontAsset font = TMP_Settings.defaultFontAsset;
        if (font == null)
        {
            Debug.LogError("TextMeshPro has no default font. Import the TMP Essential Resources.", this);
            return false;
        }

        GameObject canvasObject = new GameObject("Wave Countdown Canvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        canvasObject.AddComponent<GraphicRaycaster>();

        GameObject textObject = new GameObject("Wave Countdown", typeof(RectTransform));
        textObject.transform.SetParent(canvas.transform, false);

        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.5f, 1f);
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
