//using UnityEngine;

//public class DropZone : MonoBehaviour
//{
//    public bool menerimaUangAsli;

//    public void CheckDrop(DraggableObject uang)
//    {
//        if (uang != null && !uang.sudahDimasukkan)
//        {
//            uang.sudahDimasukkan = true;

//            if (uang.isAsli == menerimaUangAsli)
//            {
//                GameManager.Instance.TambahUang(uang.isAsli);
//            }
//            else
//            {
//                GameManager.Instance.KurangiWaktu(5f);
//            }

//            Destroy(uang.gameObject); // Hilangkan uang dari scene
//        }
//    }
//}

using UnityEngine;

public class DropZone : MonoBehaviour
{
    public bool menerimaUangAsli;

    public void CheckDrop(DraggableObject uang)
    {
        if (uang != null && !uang.sudahDimasukkan)
        {
            uang.sudahDimasukkan = true;

            if (uang.isAsli == menerimaUangAsli)
            {
                GameManager.Instance.TambahUang(uang.isAsli);
            }
            else
            {
                GameManager.Instance.TambahKesalahan();
                GameManager.Instance.KurangiWaktu(5f);
            }

            Destroy(uang.gameObject); // Hilangkan uang dari scene
        }
    }
}
