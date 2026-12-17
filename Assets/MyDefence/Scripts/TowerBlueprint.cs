using UnityEngine;

[System.Serializable]
public class TowerBlueprint
{
    [SerializeField] private GameObject towerPrefab;
    [SerializeField, Min(0)] private int price;

    public GameObject TowerPrefab => towerPrefab;
    public int Price => price;
}
