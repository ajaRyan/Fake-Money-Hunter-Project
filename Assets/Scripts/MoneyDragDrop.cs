using UnityEngine;
using UnityEngine.EventSystems;

public class MoneyDragDrop : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private Vector3 startPosition;
    private Canvas canvas;

    private void Start()
    {
        // Optional: cari canvas agar posisi tidak loncat
        canvas = FindObjectOfType<Canvas>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        startPosition = transform.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;
        transform.position = mousePos;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Collider2D hit = Physics2D.OverlapPoint(transform.position);
        MoneyItem money = GetComponent<MoneyItem>();

        if (hit != null && money != null)
        {
            string targetTag = hit.tag;

            if ((money.moneyTag == "FakeMoney" && targetTag == "KotakHijau") ||
                (money.moneyTag == "RealMoney" && targetTag == "Brankas"))
            {
                Destroy(gameObject); // Uang berhasil dimasukkan
            }
            else
            {
                FindObjectOfType<GameManager>().Penalize(); // Salah, kurangi waktu
                transform.position = startPosition; // Kembalikan ke posisi awal
            }
        }
        else
        {
            transform.position = startPosition;
        }
    }
}