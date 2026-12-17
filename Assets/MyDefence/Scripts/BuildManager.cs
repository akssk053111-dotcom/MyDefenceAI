using UnityEngine;

public class BuildManager : MonoBehaviour
{
    public static BuildManager Instance { get; private set; }

    [SerializeField] private TowerBlueprint machineGunTower;
    [SerializeField] private TowerBlueprint rocketTower;

    // 하단 선택 버튼으로 저장되는 "설치할 타워". 버튼을 누르기 전에는 비어 있다.
    private TowerBlueprint towerToBuild;

    public bool HasTowerToBuild => towerToBuild != null && towerToBuild.TowerPrefab != null;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError("Only one BuildManager can exist in the scene.", this);
            Destroy(this);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    // 첫번째 선택 버튼 (Button OnClick에 연결)
    public void SelectMachineGunTower()
    {
        SelectTower(machineGunTower, "머신건 타워");
    }

    // 두번째 선택 버튼 (Button OnClick에 연결)
    public void SelectRocketTower()
    {
        SelectTower(rocketTower, "로켓 타워");
    }

    private void SelectTower(TowerBlueprint blueprint, string towerName)
    {
        if (blueprint == null || blueprint.TowerPrefab == null)
        {
            Debug.LogError($"BuildManager: {towerName} 프리팹이 연결되지 않았습니다.", this);
            return;
        }

        towerToBuild = blueprint;
        Debug.Log($"{towerName} 선택 (가격: {blueprint.Price} Gold)");
    }

    public void BuildTowerOnTile(Tile tile)
    {
        if (tile == null)
        {
            Debug.LogError("Cannot build a tower on a null tile.", this);
            return;
        }

        if (!HasTowerToBuild || tile.IsOccupied)
        {
            Debug.Log("타워를 설치하지 못했습니다.!!");
            return;
        }

        // 돈이 부족하면 건설하지 않는다.
        if (!GameData.UseMoney(towerToBuild.Price))
        {
            Debug.Log("돈이 부족합니다");
            return;
        }

        Debug.Log($"건설하고 남은돈 : {GameData.money}");

        Vector3 position = tile.transform.position;
        Collider tileCollider = tile.GetComponent<Collider>();
        if (tileCollider != null)
        {
            position.y = tileCollider.bounds.max.y;
        }

        Instantiate(towerToBuild.TowerPrefab, position, Quaternion.identity);
        tile.SetOccupied();
    }
}
