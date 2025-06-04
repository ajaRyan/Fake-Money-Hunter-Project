//using UnityEngine;
//<<<<<<< HEAD

//public class MoneyItem : MonoBehaviour
//{
//    [HideInInspector] public string moneyTag; // RealMoney atau FakeMoney
//    private GameObject purpleSpot;
//    private bool isBeingScanned = false;

//    public float floatStreanght = 0.1f;
//    public float floatSpeed = 1f;
//    private Vector3 starPos;
//    public bool isDragging = false;

//    void Start()
//    {
//        purpleSpot = transform.Find("Bercak")?.gameObject;
//        if (purpleSpot != null)
//        {
//            var sr = purpleSpot.GetComponent<SpriteRenderer>();
//            if (sr != null)
//            {
//                var color = sr.color;
//                color.a = 0f; // mulai transparan
//                sr.color = color;
//            }
//        }

//        starPos = transform.position;
//=======
//using UnityEngine.InputSystem; // Tambahkan ini

//public class MoneyItem : MonoBehaviour
//{
//    private MoneyGameManager gameManager;
//    private bool isAsli;

//    public void OnUangClicked(bool isAsli, GameObject Uang)
//    {
//        Debug.Log("Klik terdektesi! uang asli" + isAsli);
//    }

//    public void Setup(MoneyGameManager manager, bool asli)
//    {
//        gameManager = manager;
//        isAsli = asli;

//        if (gameObject.GetComponent<Collider2D>() == null)
//            gameObject.AddComponent<BoxCollider2D>();
//>>>>>>> origin/scene/level4
//    }

//    void Update()
//    {
//<<<<<<< HEAD
//        if (moneyTag == "FakeMoney" && purpleSpot != null)
//        {
//            var sr = purpleSpot.GetComponent<SpriteRenderer>();
//            if (sr != null)
//            {
//                var color = sr.color;
//                color.a = isBeingScanned ? 1f : 0f; // tampilkan atau sembunyikan
//                sr.color = color;
//            }
//        }

//        isBeingScanned = false; // reset sinyal setiap frame

//        if (!isDragging)
//        {
//            float offsetY = Mathf.Sin(Time.time * floatSpeed) * floatStreanght;
//            transform.position = new Vector3(starPos.x, starPos.y + offsetY, starPos.z);
//        }
//    }

//    public void SetScanned(bool scanned)
//    {
//        isBeingScanned = scanned;
//=======
//        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
//        {
//            Vector2 touchPos = Camera.main.ScreenToWorldPoint(Touchscreen.current.primaryTouch.position.ReadValue());
//            RaycastHit2D hit = Physics2D.Raycast(touchPos, Vector2.zero);

//            if (hit.collider != null && hit.collider.gameObject == gameObject)
//            {
//                gameManager.OnUangClicked(isAsli, gameObject);
//            }
//        }
//>>>>>>> origin/scene/level4
//    }
//}

using UnityEngine;
using UnityEngine.InputSystem; // Tambahkan ini

public class MoneyItem : MonoBehaviour
{
    [HideInInspector] public string moneyTag; // RealMoney atau FakeMoney
    private GameObject purpleSpot;
    private bool isBeingScanned = false;

    public float floatStreanght = 0.1f;
    public float floatSpeed = 1f;
    private Vector3 starPos;
    public bool isDragging = false;

    private MoneyGameManager gameManager;
    private bool isAsli;

    void Start()
    {
        purpleSpot = transform.Find("Bercak")?.gameObject;
        if (purpleSpot != null)
        {
            var sr = purpleSpot.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                var color = sr.color;
                color.a = 0f; // mulai transparan
                sr.color = color;
            }
        }

        starPos = transform.position;

        if (gameObject.GetComponent<Collider2D>() == null)
            gameObject.AddComponent<BoxCollider2D>();
    }

    void Update()
    {
        // Untuk deteksi klik touchscreen
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            Vector2 touchPos = Camera.main.ScreenToWorldPoint(Touchscreen.current.primaryTouch.position.ReadValue());
            RaycastHit2D hit = Physics2D.Raycast(touchPos, Vector2.zero);

            if (hit.collider != null && hit.collider.gameObject == gameObject)
            {
                gameManager.OnUangClicked(isAsli, gameObject);
            }
        }

        // Efek bercak & floating untuk uang palsu
        if (moneyTag == "FakeMoney" && purpleSpot != null)
        {
            var sr = purpleSpot.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                var color = sr.color;
                color.a = isBeingScanned ? 1f : 0f;
                sr.color = color;
            }
        }

        isBeingScanned = false;

        if (!isDragging)
        {
            float offsetY = Mathf.Sin(Time.time * floatSpeed) * floatStreanght;
            transform.position = new Vector3(starPos.x, starPos.y + offsetY, starPos.z);
        }
    }

    public void SetScanned(bool scanned)
    {
        isBeingScanned = scanned;
    }

    public void Setup(MoneyGameManager manager, bool asli)
    {
        gameManager = manager;
        isAsli = asli;
    }
}