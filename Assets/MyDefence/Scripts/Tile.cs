using UnityEngine;

public class Tile : MonoBehaviour
{
    [SerializeField] private Color hoverColor = new Color(0.5f, 1f, 0f);

    private Renderer tileRenderer;
    private Color originalColor;

    public bool IsOccupied { get; private set; }

    private void Awake()
    {
        tileRenderer = GetComponent<Renderer>();
        if (tileRenderer == null)
        {
            Debug.LogError("Tile requires a Renderer component.", this);
            enabled = false;
            return;
        }

        originalColor = tileRenderer.material.color;
    }

    private void OnMouseEnter()
    {
        tileRenderer.material.color = hoverColor;
    }

    private void OnMouseExit()
    {
        tileRenderer.material.color = originalColor;
    }

    private void OnMouseDown()
    {
        if (BuildManager.Instance == null)
        {
            Debug.LogError("BuildManager is not available in the scene.", this);
            return;
        }

        BuildManager.Instance.BuildTowerOnTile(this);
    }

    public void SetOccupied()
    {
        IsOccupied = true;
    }
}
