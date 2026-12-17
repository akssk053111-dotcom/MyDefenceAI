using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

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
        // 선택된 타워가 없으면(선택 버튼을 누르지 않았으면) 색을 바꾸지 않는다.
        if (IsPointerOverUI() || BuildManager.Instance == null || !BuildManager.Instance.HasTowerToBuild)
        {
            return;
        }

        tileRenderer.material.color = hoverColor;
    }

    // 지금 마우스 위치에 UI(버튼 등)가 있는지 바로 검사한다.
    // (EventSystem.IsPointerOverGameObject는 Input System에서 이전 프레임 기준이라 버튼을 누른 직후 타일 클릭을 막아버린다)
    private static readonly List<RaycastResult> uiHits = new List<RaycastResult>();

    private static bool IsPointerOverUI()
    {
        if (EventSystem.current == null || Mouse.current == null)
        {
            return false;
        }

        var pointerData = new PointerEventData(EventSystem.current)
        {
            position = Mouse.current.position.ReadValue()
        };
        uiHits.Clear();
        EventSystem.current.RaycastAll(pointerData, uiHits);
        return uiHits.Count > 0;
    }

    private void OnMouseExit()
    {
        tileRenderer.material.color = originalColor;
    }

    private void OnMouseDown()
    {
        // 버튼(UI)을 누를 때 뒤에 있는 타일까지 클릭되지 않게 한다.
        if (IsPointerOverUI())
        {
            return;
        }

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
