using UnityEngine;
using UnityEngine.EventSystems;

public class MoneyDragDrop : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private Vector3 startPosition;
    private Canvas canvas;
    public Sprite BrankasUpdate;
    public Sprite KotakUpdate;
    public Sprite brankasZonk;
    public Sprite KotakZonk;

    private bool isDragging = false;
    private Vector3 offset;
    private MoneyItemLV3 floatingEffect;



    private void Start()
    {
        canvas = FindFirstObjectByType<Canvas>();

        floatingEffect = GetComponent<MoneyItemLV3>(); //untuk sinyal ke script uang agar bisa float animation
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        startPosition = transform.position;

        startPosition = transform.position; // Update posisi awal saat drag dimulai

        if (floatingEffect != null)
        {
            floatingEffect.isDragging = true; // Sinyal ke MoneyItem bahwa sedang di-drag
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;
        transform.position = mousePos;

    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if(floatingEffect != null)
        {
            floatingEffect.isDragging = false; // Sinyal ke MoneyItem bahwa tidak lagi di-drag
        }

        Collider2D hit = Physics2D.OverlapCircle(transform.position, 0.1f);
        MoneyItemLV3 money = GetComponent<MoneyItemLV3>();
        if (hit != null)
        {
            Debug.Log("Hit object: " + hit.name + " with tag: " + hit.tag);
        }

        if (hit == null || money == null) return;

        string targetTag = hit.tag;
        bool isFake = money.moneyTag == "FakeMoney";
        bool correct = (isFake && targetTag == "KotakMerah") || (!isFake && targetTag == "Brankas");

        if (targetTag == "KotakMerah" || targetTag == "Brankas")
        {

            if (correct) // ganti sprites sesuai tempat drop  
            {
                if (targetTag == "Brankas" && BrankasUpdate != null)
                {
                    hit.GetComponent<SpriteRenderer>().sprite = BrankasUpdate;
                }
                else if (targetTag == "KotakMerah" && KotakUpdate != null)
                {
                    hit.GetComponent<SpriteRenderer>().sprite = KotakUpdate;
                }
            }
            else
            {
                FindFirstObjectByType<GameManager>().Penalize();
                if (targetTag == "Brankas" && brankasZonk != null)
                {
                    hit.GetComponent<SpriteRenderer>().sprite = brankasZonk;
                }
                else if (targetTag == "KotakMerah" && KotakZonk != null)
                {
                   hit.GetComponent<SpriteRenderer>().sprite = KotakZonk;
                }
            }

            Destroy(gameObject); // Hilangkan uang baik benar atau salah  
                                 // Di luar target → tidak ada penalti dan uang tetap  
        }
    }
}
