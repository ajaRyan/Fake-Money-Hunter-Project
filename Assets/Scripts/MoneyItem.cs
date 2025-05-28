using UnityEngine;

public class MoneyItem : MonoBehaviour
{
    [HideInInspector] public string moneyTag; // RealMoney atau FakeMoney
    private GameObject purpleSpot;
    private bool isBeingScanned = false;
    
    public float floatStreanght = 0.1f; // Kekuatan mengapung
    public float floatSpeed = 1f; // Kecepatan mengapung
    private Vector3 starPos;

    public bool isDragging = false; // Apakah uang sedang di-drag
    void Start()
    {
        purpleSpot = transform.Find("Bercak")?.gameObject;
        if (purpleSpot != null)
            purpleSpot.SetActive(false);

        starPos = transform.position;
    }

    void Update()
    {
        if (moneyTag == "FakeMoney" && purpleSpot != null)
            purpleSpot.SetActive(isBeingScanned);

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
}