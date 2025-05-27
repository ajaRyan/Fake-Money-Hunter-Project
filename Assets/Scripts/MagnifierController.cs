using UnityEngine;
using UnityEngine.InputSystem; // Input System Baru

[RequireComponent(typeof(SpriteRenderer))]
public class MagnifierController : MonoBehaviour
{
    public Material magnifyMaterial;
    public Camera mainCamera;
    public float zoomLevel = 0.2f;

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (magnifyMaterial != null)
        {
            magnifyMaterial.SetFloat("_Zoom", zoomLevel);
        }
    }

    void Update()
    {
        if (Touchscreen.current == null) return;

        var touch = Touchscreen.current.primaryTouch;

        if (touch.press.isPressed)
        {
            Vector2 touchPos = touch.position.ReadValue();

            // Konversi ke UV (0 - 1)
            Vector2 uvPos = mainCamera.ScreenToViewportPoint(touchPos);

            if (magnifyMaterial != null)
            {
                magnifyMaterial.SetVector("_Center", uvPos);
            }

            // (Opsional) Pindahkan objek ke posisi jari
            Vector3 worldPos = mainCamera.ScreenToWorldPoint(new Vector3(touchPos.x, touchPos.y, 0));
            transform.position = new Vector3(worldPos.x, worldPos.y, transform.position.z);
        }
    }
}