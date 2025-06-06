using UnityEngine;

public class MoneyItemLV3 : MonoBehaviour
{
    [HideInInspector] public string moneyTag; // RealMoney atau FakeMoney
    private GameObject purpleSpot;
    private bool isBeingScanned = false;

    public float floatStreanght = 0.1f;
    public float floatSpeed = 1f;
    private Vector3 starPos;
    public bool isDragging = false;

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
    }

    void Update()
    {
        if (moneyTag == "FakeMoney" && purpleSpot != null)
        {
            var sr = purpleSpot.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                var color = sr.color;
                color.a = isBeingScanned ? 1f : 0f; // tampilkan atau sembunyikan
                sr.color = color;
            }
        }

        isBeingScanned = false; // reset sinyal setiap frame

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
}