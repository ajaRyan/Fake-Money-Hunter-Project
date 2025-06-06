using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Collider2D))]
public class DragProlog : MonoBehaviour
{
    [Header("Drop Settings")]
    public string targetTag = "Target";
    public bool destroyOnValidDrop = true;
    public float dropCheckRadius = 0.5f;

    private Vector3 originalPosition;
    private Vector3 offset;
    private bool isDragging = false;
    private Camera mainCamera;
    private Collider2D objectCollider;


    
    private void Awake()
    {
        mainCamera = Camera.main;
        objectCollider = GetComponent<Collider2D>();

        if (objectCollider == null)
        {
            Debug.LogError("No Collider2D found on this GameObject!", this);
        }

        if (mainCamera == null)
        {
            Debug.LogError("No Main Camera found in scene!", this);
        }
    }

    private void Update()
    {
        // Handle both mouse and touch input
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            StartDrag(Mouse.current.position.ReadValue());
        }
        else if (Mouse.current != null && Mouse.current.leftButton.isPressed && isDragging)
        {
            ContinueDrag(Mouse.current.position.ReadValue());
        }
        else if (Mouse.current != null && Mouse.current.leftButton.wasReleasedThisFrame && isDragging)
        {
            EndDrag();
        }

        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            StartDrag(Touchscreen.current.primaryTouch.position.ReadValue());
        }
        else if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed && isDragging)
        {
            ContinueDrag(Touchscreen.current.primaryTouch.position.ReadValue());
        }
        else if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasReleasedThisFrame && isDragging)
        {
            EndDrag();
        }
    }

    private void StartDrag(Vector2 screenPosition)
    {
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, mainCamera.nearClipPlane));
        worldPos.z = 0f;

        RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero);
        if (hit.collider != null && hit.collider.gameObject == gameObject)
        {
            originalPosition = transform.position;
            offset = transform.position - worldPos;
            isDragging = true;
            objectCollider.enabled = false;
        }
    }

    private void ContinueDrag(Vector2 screenPosition)
    {
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, mainCamera.nearClipPlane));
        worldPos.z = 0f;
        transform.position = worldPos + offset;
    }

    private void EndDrag()
    {
        isDragging = false;
        objectCollider.enabled = true;

        // Check for valid drop
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, dropCheckRadius);
        bool validDrop = false;

        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag(targetTag))
            {
                validDrop = true;
                break;
            }
        }

        if (validDrop && destroyOnValidDrop)
        {
            Destroy(gameObject);
        }
        
    }
}