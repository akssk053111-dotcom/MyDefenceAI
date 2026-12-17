using UnityEngine;

public class BuildManager : MonoBehaviour
{
    public static BuildManager Instance { get; private set; }

    [SerializeField] private GameObject machineGunTowerPrefab;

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

    public void BuildTowerOnTile(Tile tile)
    {
        if (tile == null)
        {
            Debug.LogError("Cannot build a tower on a null tile.", this);
            return;
        }

        if (machineGunTowerPrefab == null)
        {
            Debug.LogError("BuildManager requires a Machine Gun Tower prefab.", this);
            return;
        }

        if (tile.IsOccupied)
        {
            return;
        }

        Vector3 position = tile.transform.position;
        Collider tileCollider = tile.GetComponent<Collider>();
        if (tileCollider != null)
        {
            position.y = tileCollider.bounds.max.y;
        }

        Instantiate(machineGunTowerPrefab, position, Quaternion.identity);
        tile.SetOccupied();
    }
}
