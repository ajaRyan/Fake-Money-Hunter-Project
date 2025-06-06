using UnityEngine;

public class UVScanner : MonoBehaviour
{
    private void Start()
    {
        var sr = GetComponent<SpriteRenderer>();
        var color = sr.color;
        color.a = 0.5f;
        sr.color = color;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        MoneyItemLV3 money = other.GetComponent<MoneyItemLV3>();
        if (money != null)
        {
            money.SetScanned(true); // Beri sinyal ke uang bahwa sedang discan
        }
    }
}