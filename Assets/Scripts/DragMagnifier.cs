using UnityEngine;
using UnityEngine.InputSystem;

public class DragMagnifier : MonoBehaviour
{
    private bool dragging = false;
    private Vector3 offset;

    void Update()
    {
        // Untuk mouse (di Editor)
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            worldPos.z = 0f;
            RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero);
            if (hit.collider != null && hit.collider.gameObject == gameObject)
            {
                offset = transform.position - worldPos;
                dragging = true;
            }
        }
        else if (Mouse.current != null && Mouse.current.leftButton.isPressed && dragging)
        {
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            worldPos.z = 0f;
            transform.position = worldPos + offset;
        }
        else if (Mouse.current != null && Mouse.current.leftButton.wasReleasedThisFrame)
        {
            dragging = false;
        }

        // Untuk touchscreen (Android)
        if (Touchscreen.current != null)
        {
            var touch = Touchscreen.current.primaryTouch;
            if (touch.press.wasPressedThisFrame)
            {
                Vector2 screenPos = touch.position.ReadValue();
                Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, Camera.main.nearClipPlane));
                worldPos.z = 0f;
                RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero);
                if (hit.collider != null && hit.collider.gameObject == gameObject)
                {
                    offset = transform.position - worldPos;
                    dragging = true;
                }
            }
            else if (touch.press.isPressed && dragging)
            {
                Vector2 screenPos = touch.position.ReadValue();
                Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, Camera.main.nearClipPlane));
                worldPos.z = 0f;
                transform.position = worldPos + offset;
            }
            else if (touch.press.wasReleasedThisFrame)
            {
                dragging = false;
            }
        }
    }
}