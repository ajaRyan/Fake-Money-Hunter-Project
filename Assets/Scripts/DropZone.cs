using UnityEngine;

public class DropZone : MonoBehaviour
{
    public enum TipeDrop { Brankas, TempatUangPalsu }
    public TipeDrop tipeDrop;

    private void OnTriggerEnter2D(Collider2D other)
    {
        DraggableObject uang = other.GetComponent<DraggableObject>();
        if (uang != null)
        {
            bool benar = (tipeDrop == TipeDrop.Brankas && !uang.adalahUangPalsu)
                      || (tipeDrop == TipeDrop.TempatUangPalsu && uang.adalahUangPalsu);

            GameManager.Instance.OnUangDimasukkan(benar);
            Destroy(other.gameObject); // Hapus uang yang sudah dimasukkan
        }
    }
}

//using UnityEngine;

//public class DropZone : MonoBehaviour
//{
//    public bool untukUangPalsu;

//    private void OnTriggerEnter2D(Collider2D other)
//    {
//        DraggableObject uang = other.GetComponent<DraggableObject>();
//        if (uang == null) return;

//        GameManager gameManager = GameManager.Instance;

//        if (uang.adalahUangPalsu == untukUangPalsu)
//        {
//            gameManager.UangBenar(other.gameObject);
//        }
//        else
//        {
//            gameManager.UangSalah(other.gameObject);
//        }
//    }
//}


