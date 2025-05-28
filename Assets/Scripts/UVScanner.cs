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
        if (other.gameObject.name == "bercak")
        {
            var renderer = other.GetComponent<SpriteRenderer>();
            if (renderer != null)
            {
                var color = renderer.color;
                color.a = 1f; // tampilkan penuh
                renderer.color = color;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.name == "bercak")
        {
            var renderer = other.GetComponent<SpriteRenderer>();
            if (renderer != null)
            {
                var color = renderer.color;
                color.a = 0f; // sembunyikan saat keluar
                renderer.color = color;
            }
        }
    }
}