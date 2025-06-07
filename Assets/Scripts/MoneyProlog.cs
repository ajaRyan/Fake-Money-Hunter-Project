using UnityEngine;

public class MoneyProlog : MonoBehaviour
{
    public string destroyTag; // Tag yang akan menyebabkan objek ini hancur saat bersentuhan

    private Vector3 offset;
    private bool isDragging = false;

    void Update()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        if (isDragging)
        {
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            transform.position = new Vector3(mousePosition.x, mousePosition.y, 0);
        }
#endif

#if UNITY_ANDROID
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            Vector3 touchPosition = Camera.main.ScreenToWorldPoint(touch.position);
            touchPosition.z = 0;

            switch (touch.phase)
            {
                case TouchPhase.Began:
                    if (IsTouchingThisObject(touchPosition))
                    {
                        isDragging = true;
                        offset = transform.position - touchPosition;
                    }
                    break;

                case TouchPhase.Moved:
                    if (isDragging)
                    {
                        transform.position = touchPosition + offset;
                    }
                    break;

                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    isDragging = false;
                    break;
            }
        }
#endif
    }

    private void OnMouseDown()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        isDragging = true;
        offset = transform.position - Camera.main.ScreenToWorldPoint(Input.mousePosition);
        offset.z = 0;
#endif
    }

    private void OnMouseUp()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        isDragging = false;
#endif
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(destroyTag))
        {
            Destroy(gameObject);
        }
    }

    private bool IsTouchingThisObject(Vector3 touchPosition)
    {
        Collider2D col = GetComponent<Collider2D>();
        return col == Physics2D.OverlapPoint(touchPosition);
    }
}
