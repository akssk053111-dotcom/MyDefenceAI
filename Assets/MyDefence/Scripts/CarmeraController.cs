using UnityEngine;
using UnityEngine.InputSystem;

public class CarmeraController : MonoBehaviour
{
    [SerializeField, Min(0f)] private float moveSpeed = 10f;
    [SerializeField, Min(0f)] private float edgeSize = 20f;
    [SerializeField, Min(0f)] private float zoomSpeed = 4f;
    [SerializeField, Min(0f)] private float minHeight = 10f;
    [SerializeField, Min(0f)] private float maxHeight = 25f;

    private void Update()
    {
        MoveCamera();
        ZoomCamera();
    }

    private void MoveCamera()
    {
        Vector2 input = Vector2.zero;
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) input.y += 1f;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) input.y -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) input.x += 1f;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) input.x -= 1f;
        }

        Mouse mouse = Mouse.current;
        if (mouse != null)
        {
            Vector2 mousePosition = mouse.position.ReadValue();
            if (mousePosition.x >= 0f && mousePosition.x <= Screen.width &&
                mousePosition.y >= 0f && mousePosition.y <= Screen.height)
            {
                if (mousePosition.x <= edgeSize) input.x -= 1f;
                else if (mousePosition.x >= Screen.width - edgeSize) input.x += 1f;

                if (mousePosition.y <= edgeSize) input.y -= 1f;
                else if (mousePosition.y >= Screen.height - edgeSize) input.y += 1f;
            }
        }

        if (input.sqrMagnitude <= 0f)
        {
            return;
        }

        input = Vector2.ClampMagnitude(input, 1f);
        Vector3 movement = new Vector3(input.x, 0f, input.y) * moveSpeed * Time.deltaTime;
        transform.position += movement;
    }

    private void ZoomCamera()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null)
        {
            return;
        }

        float scroll = mouse.scroll.ReadValue().y;
        if (Mathf.Approximately(scroll, 0f))
        {
            return;
        }

        // Input System devices can report wheel movement as either 1-unit notches or 120-unit ticks.
        float normalizedScroll = Mathf.Abs(scroll) > 10f ? scroll / 120f : scroll;
        float height = transform.position.y - normalizedScroll * zoomSpeed;
        Vector3 position = transform.position;
        position.y = Mathf.Clamp(height, minHeight, maxHeight);
        transform.position = position;
    }
}
