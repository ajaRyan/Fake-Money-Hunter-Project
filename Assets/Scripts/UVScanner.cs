using UnityEngine;

public class UVScanner : MonoBehaviour
{
    private void Start()
    {
        var sr = GetComponent<SpriteRenderer>();
        sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 0.5f);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        var money = other.GetComponent<MoneyItem>();
        if (money != null)
            money.SetScanned(true);
    }
}