using UnityEngine;
using UnityEngine.EventSystems;

public class MoneyDragDrop : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private Vector3 startPosition;
    private Canvas canvas;

    private void Start()
    {
        canvas = FindFirstObjectByType<Canvas>();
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

        if (hit == null || money == null) return;

        string targetTag = hit.tag;
        bool isFake = money.moneyTag == "FakeMoney";
        bool correct = (isFake && targetTag == "KotakMerah") || (!isFake && targetTag == "Brankas");

        if (targetTag == "KotakMerah" || targetTag == "Brankas")
        {
            if (!correct)                FindFirstObjectByType<GameManager>().Penalize();


            Destroy(gameObject); // Hilangkan uang baik benar atau salah
        // Di luar target → tidak ada penalti dan uang tetap
        }
    }
}