using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DropBerangkas : MonoBehaviour, IDropHandler
{
    public Image berangkasImage;
    public Sprite berangkasBerisi;

    public void OnDrop(PointerEventData eventData)
    {
        GameObject dropped = eventData.pointerDrag;

        if (dropped != null && dropped.CompareTag("Uang")) // pastikan ini adalah uang
        {
            berangkasImage.sprite = berangkasBerisi; // ubah jadi berisi
            dropped.SetActive(false); // sembunyikan uang setelah masuk
        }
    }
}
