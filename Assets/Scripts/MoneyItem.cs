using UnityEngine;

public class MoneyItem : MonoBehaviour
{
    [HideInInspector] public string moneyTag; // RealMoney atau FakeMoney
    private GameObject purpleSpot;
    private bool isBeingScanned = false;

    void Start()
    {
        purpleSpot = transform.Find("Bercak")?.gameObject;
        if (purpleSpot != null)
            purpleSpot.SetActive(false);
    }

    void Update()
    {
        if (moneyTag == "FakeMoney" && purpleSpot != null)
            purpleSpot.SetActive(isBeingScanned);

        isBeingScanned = false;
    }

    public void SetScanned(bool scanned)
    {
        isBeingScanned = scanned;
    }
}