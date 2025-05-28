// DraggableObject.cs true
using UnityEngine;
using UnityEngine.InputSystem;

public class DraggableObject : MonoBehaviour
{
    private bool dragging = false;
    private Vector3 offset;

    public bool adalahUangPalsu; // atur di inspector prefab

    void Update()
    {
        // Input untuk mouse (Editor)
        if (Mouse.current != null)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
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
            else if (Mouse.current.leftButton.isPressed && dragging)
            {
                Vector3 worldPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
                worldPos.z = 0f;
                transform.position = worldPos + offset;
            }
            else if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                if (dragging)
                    CekDrop();

                dragging = false;
            }
        }

        // Input untuk touch (Android)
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
                if (dragging)
                    CekDrop();

                dragging = false;
            }
        }
    }

    void CekDrop()
    {
        Collider2D hit = Physics2D.OverlapPoint(transform.position);
        if (hit != null)
        {
            if (adalahUangPalsu && hit.CompareTag("DropPalsu"))
            {
                GameManager.Instance.UangBenar();
                Destroy(gameObject);
            }
            else if (!adalahUangPalsu && hit.CompareTag("DropBrankas"))
            {
                GameManager.Instance.UangBenar();
                Destroy(gameObject);
            }
            else
            {
                GameManager.Instance.UangSalah();
                Destroy(gameObject);
            }
        }
        else
        {
            GameManager.Instance.UangSalah();
            Destroy(gameObject);
        }
    }
}

//using UnityEngine;

//public class DraggableObject : MonoBehaviour
//{
//    private bool dragging = false;
//    private Vector3 offset;

//    public bool adalahUangPalsu; // Atur di Inspector

//    void Update()
//    {
//        if (Input.GetMouseButtonDown(0))
//        {
//            Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
//            worldPos.z = 0f;

//            Collider2D hit = Physics2D.OverlapPoint(worldPos);
//            if (hit != null && hit.gameObject == gameObject)
//            {
//                offset = transform.position - worldPos;
//                dragging = true;
//            }
//        }
//        else if (Input.GetMouseButton(0) && dragging)
//        {
//            Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
//            worldPos.z = 0f;
//            transform.position = worldPos + offset;
//        }
//        else if (Input.GetMouseButtonUp(0) && dragging)
//        {
//            dragging = false;
//            CekDrop();
//        }
//    }

//    void CekDrop()
//    {
//        Collider2D drop = Physics2D.OverlapPoint(transform.position);
//        if (drop != null)
//        {
//            if (adalahUangPalsu && drop.CompareTag("DropPalsu"))
//            {
//                GameManager.Instance.UangBenar(this.gameObject);
//            }
//            else if (!adalahUangPalsu && drop.CompareTag("DropBrankas"))
//            {
//                GameManager.Instance.UangBenar(this.gameObject);
//            }
//            else
//            {
//                GameManager.Instance.UangSalah();
//            }
//        }
//        else
//        {
//            GameManager.Instance.UangSalah();
//        }
//    }
//}

//using UnityEngine;

//public class DraggableObject : MonoBehaviour
//{
//    private bool dragging = false;
//    private Vector3 offset;
//    private Camera cam;

//    public bool adalahUangPalsu;

//    void Start()
//    {
//        cam = Camera.main;
//    }

//    void Update()
//    {
//#if UNITY_EDITOR
//        if (Input.GetMouseButtonDown(0))
//        {
//            Vector3 worldPos = cam.ScreenToWorldPoint(Input.mousePosition);
//            worldPos.z = 0;
//            RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero);
//            if (hit.collider != null && hit.collider.gameObject == gameObject)
//            {
//                offset = transform.position - worldPos;
//                dragging = true;
//            }
//        }
//        else if (Input.GetMouseButton(0) && dragging)
//        {
//            Vector3 worldPos = cam.ScreenToWorldPoint(Input.mousePosition);
//            worldPos.z = 0;
//            transform.position = worldPos + offset;
//        }
//        else if (Input.GetMouseButtonUp(0))
//        {
//            dragging = false;
//        }
//#endif
//    }
//}

