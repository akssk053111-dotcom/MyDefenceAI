using TMPro;
using UnityEngine;

// 화면 왼쪽 상단에 소지금(GameData.money)을 표시한다.
public class MoneyUI : MonoBehaviour
{
    [SerializeField] private TMP_Text moneyText;

    private int shownMoney = -1;

    private void Awake()
    {
        if (moneyText == null)
        {
            moneyText = GetComponent<TMP_Text>();
        }

        if (moneyText == null)
        {
            Debug.LogError("MoneyUI requires a TextMeshPro text.", this);
            enabled = false;
        }
    }

    private void Update()
    {
        // 값이 바뀌었을 때만 글자를 다시 만든다.
        if (shownMoney == GameData.money)
        {
            return;
        }

        shownMoney = GameData.money;
        moneyText.text = $"Gold : {shownMoney}";
    }
}
