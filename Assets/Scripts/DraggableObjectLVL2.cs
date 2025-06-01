//using UnityEngine;
//using UnityEngine.InputSystem;

//[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
//public class DraggableObject : MonoBehaviour
//{
//    public bool isAsli;
//    [HideInInspector] public bool sudahDimasukkan = false;

//    private Rigidbody2D rb;
//    private bool isDragging = false;
//    private Vector3 offset;

//    void Awake()
//    {
//        rb = GetComponent<Rigidbody2D>();
//    }

//    void Update()
//    {
//        if (sudahDimasukkan) return;

//        // ==== MOUSE ====
//        if (Mouse.current != null)
//        {
//            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
//            mousePos.z = 0;

//            if (Mouse.current.leftButton.wasPressedThisFrame)
//            {
//                RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);
//                if (hit.collider != null && hit.collider.gameObject == gameObject)
//                {
//                    isDragging = true;
//                    offset = transform.position - mousePos;
//                    rb.gravityScale = 0;
//                    rb.linearVelocity = Vector2.zero;
//                }
//            }

//            if (Mouse.current.leftButton.isPressed && isDragging)
//            {
//                transform.position = mousePos + offset;
//            }

//            if (Mouse.current.leftButton.wasReleasedThisFrame && isDragging)
//            {
//                Drop();
//            }
//        }

//        // ==== TOUCH ====
//        if (Touchscreen.current != null)
//        {
//            var touch = Touchscreen.current.primaryTouch;
//            Vector2 screenPos = touch.position.ReadValue();
//            Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, Camera.main.nearClipPlane));
//            worldPos.z = 0f;

//            if (touch.press.wasPressedThisFrame)
//            {
//                RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero);
//                if (hit.collider != null && hit.collider.gameObject == gameObject)
//                {
//                    isDragging = true;
//                    offset = transform.position - worldPos;
//                    rb.gravityScale = 0;
//                    rb.linearVelocity = Vector2.zero;
//                }
//            }

//            if (touch.press.isPressed && isDragging)
//            {
//                transform.position = worldPos + offset;
//            }

//            if (touch.press.wasReleasedThisFrame && isDragging)
//            {
//                Drop();
//            }
//        }
//    }

//    void Drop()
//    {
//        isDragging = false;
//        rb.gravityScale = 1;

//        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, 0.2f);
//        foreach (Collider2D col in colliders)
//        {
//            DropZone zone = col.GetComponent<DropZone>();
//            if (zone != null)
//            {
//                zone.CheckDrop(this);
//                break;
//            }
//        }
//    }

//    public bool IsDragging()
//    {
//        return isDragging;
//    }
//}

using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class DraggableObject : MonoBehaviour
{
    public bool isAsli;
    [HideInInspector] public bool sudahDimasukkan = false;

    private Rigidbody2D rb;
    private bool isDragging = false;
    private Vector3 offset;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (sudahDimasukkan) return;

        // ==== MOUSE ====
        if (Mouse.current != null)
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            mousePos.z = 0;

            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);
                if (hit.collider != null && hit.collider.gameObject == gameObject)
                {
                    isDragging = true;
                    offset = transform.position - mousePos;
                    rb.gravityScale = 0;
                    rb.linearVelocity = Vector2.zero;
                }
            }

            if (Mouse.current.leftButton.isPressed && isDragging)
            {
                transform.position = mousePos + offset;
            }

            if (Mouse.current.leftButton.wasReleasedThisFrame && isDragging)
            {
                Drop();
            }
        }

        // ==== TOUCH ====
        if (Touchscreen.current != null)
        {
            var touch = Touchscreen.current.primaryTouch;
            Vector2 screenPos = touch.position.ReadValue();
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, Camera.main.nearClipPlane));
            worldPos.z = 0f;

            if (touch.press.wasPressedThisFrame)
            {
                RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero);
                if (hit.collider != null && hit.collider.gameObject == gameObject)
                {
                    isDragging = true;
                    offset = transform.position - worldPos;
                    rb.gravityScale = 0;
                    rb.linearVelocity = Vector2.zero;
                }
            }

            if (touch.press.isPressed && isDragging)
            {
                transform.position = worldPos + offset;
            }

            if (touch.press.wasReleasedThisFrame && isDragging)
            {
                Drop();
            }
        }
    }

    void Drop()
    {
        isDragging = false;
        rb.gravityScale = 1;

        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, 0.2f);
        foreach (Collider2D col in colliders)
        {
            DropZone zone = col.GetComponent<DropZone>();
            if (zone != null)
            {
                zone.CheckDrop(this);
                break;
            }
        }
    }

    public bool IsDragging()
    {
        return isDragging;
    }
}
