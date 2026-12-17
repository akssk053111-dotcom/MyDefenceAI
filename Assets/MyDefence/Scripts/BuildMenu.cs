using UnityEngine;
using UnityEngine.UI;

// 화면 하단 타워 선택 메뉴
// - 첫번째 버튼: 머신건 타워 선택
// - 두번째 버튼: 로켓 타워 선택
// 선택된 버튼은 색으로 표시한다.
public class BuildMenu : MonoBehaviour
{
    [SerializeField] private Button machineGunButton;
    [SerializeField] private Button rocketTowerButton;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color selectedColor = new Color(1f, 0.85f, 0.3f);

    private void Start()
    {
        if (machineGunButton == null || rocketTowerButton == null)
        {
            Debug.LogError("BuildMenu: 버튼 2개를 모두 연결해야 합니다.", this);
            enabled = false;
            return;
        }

        machineGunButton.onClick.AddListener(OnClickMachineGun);
        rocketTowerButton.onClick.AddListener(OnClickRocketTower);
        Highlight(null);
    }

    private void OnDestroy()
    {
        if (machineGunButton != null) machineGunButton.onClick.RemoveListener(OnClickMachineGun);
        if (rocketTowerButton != null) rocketTowerButton.onClick.RemoveListener(OnClickRocketTower);
    }

    public void OnClickMachineGun()
    {
        if (BuildManager.Instance == null)
        {
            Debug.LogError("BuildManager is not available in the scene.", this);
            return;
        }

        BuildManager.Instance.SelectMachineGunTower();
        Highlight(machineGunButton);
    }

    public void OnClickRocketTower()
    {
        if (BuildManager.Instance == null)
        {
            Debug.LogError("BuildManager is not available in the scene.", this);
            return;
        }

        BuildManager.Instance.SelectRocketTower();
        Highlight(rocketTowerButton);
    }

    private void Highlight(Button selected)
    {
        SetColor(machineGunButton, machineGunButton == selected);
        SetColor(rocketTowerButton, rocketTowerButton == selected);
    }

    private void SetColor(Button button, bool isSelected)
    {
        if (button != null && button.targetGraphic != null)
        {
            button.targetGraphic.color = isSelected ? selectedColor : normalColor;
        }
    }
}
