using UnityEngine;
using UnityEngine.InputSystem; // Tambahkan ini

public class MoneyItem : MonoBehaviour
{
    private MoneyGameManager gameManager;
    private bool isAsli;

    public void OnUangClicked(bool isAsli, GameObject Uang)
    {
        Debug.Log("Klik terdektesi! uang asli" + isAsli);
    }

    public void Setup(MoneyGameManager manager, bool asli)
    {
        gameManager = manager;
        isAsli = asli;

        if (gameObject.GetComponent<Collider2D>() == null)
            gameObject.AddComponent<BoxCollider2D>();
    }

    void Update()
    {
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            Vector2 touchPos = Camera.main.ScreenToWorldPoint(Touchscreen.current.primaryTouch.position.ReadValue());
            RaycastHit2D hit = Physics2D.Raycast(touchPos, Vector2.zero);

            if (hit.collider != null && hit.collider.gameObject == gameObject)
            {
                gameManager.OnUangClicked(isAsli, gameObject);
            }
        }
    }
}