//using UnityEngine;
//using System.Collections.Generic;

//public class RandomMixedGridSpawner : MonoBehaviour
//{
//    public GameObject uangAsliPrefab;
//    public GameObject uangPalsuPrefab;

//    public int jumlahUangAsli = 10;
//    public int jumlahUangPalsu = 3;

//    public int jumlahKolom = 5; // maksimal objek per baris
//    public float jarakX = 1.5f; // jarak horizontal antar objek
//    public float jarakY = 1.5f; // jarak vertikal antar baris

//    void Start()
//    {
//        int total = jumlahUangAsli + jumlahUangPalsu;

//        // Buat list prefab sesuai jumlah
//        List<GameObject> objekCampuran = new List<GameObject>();
//        for (int i = 0; i < jumlahUangAsli; i++) objekCampuran.Add(uangAsliPrefab);
//        for (int i = 0; i < jumlahUangPalsu; i++) objekCampuran.Add(uangPalsuPrefab);

//        // Acak urutannya
//        Shuffle(objekCampuran);

//        // Spawn dalam bentuk grid
//        Vector3 startPos = transform.position;
//        for (int i = 0; i < total; i++)
//        {
//            int kolom = i % jumlahKolom;
//            int baris = i / jumlahKolom;

//            Vector3 pos = startPos + new Vector3(jarakX * kolom, 0, -jarakY * baris);
//            Instantiate(objekCampuran[i], pos, Quaternion.identity);
//        }
//    }

//    // Fungsi untuk mengacak list
//    void Shuffle(List<GameObject> list)
//    {
//        for (int i = 0; i < list.Count; i++)
//        {
//            int rand = Random.Range(i, list.Count);
//            GameObject temp = list[i];
//            list[i] = list[rand];
//            list[rand] = temp;
//        }
//    }
//}

using UnityEngine;
using System.Collections.Generic;

public class SpawnItem : MonoBehaviour
{
    public List<GameObject> uangAsliPrefabs;   // Bisa isi lebih dari 1 prefab
    public List<GameObject> uangPalsuPrefabs;

    public int jumlahUangAsli = 10;
    public int jumlahUangPalsu = 3;

    public int jumlahKolom = 5; // maksimal objek per baris
    public float jarakX = 1.5f; // jarak horizontal antar objek
    public float jarakY = 1.5f; // jarak vertikal antar baris

    void Start()
    {
        int total = jumlahUangAsli + jumlahUangPalsu;

        // Buat list objek campuran dari prefab acak
        List<GameObject> objekCampuran = new List<GameObject>();

        for (int i = 0; i < jumlahUangAsli; i++)
        {
            GameObject prefabAsli = uangAsliPrefabs[Random.Range(0, uangAsliPrefabs.Count)];
            objekCampuran.Add(prefabAsli);
        }

        for (int i = 0; i < jumlahUangPalsu; i++)
        {
            GameObject prefabPalsu = uangPalsuPrefabs[Random.Range(0, uangPalsuPrefabs.Count)];
            objekCampuran.Add(prefabPalsu);
        }

        // Acak urutan campuran
        Shuffle(objekCampuran);

        // Spawn dalam bentuk grid
        Vector3 startPos = transform.position;
        for (int i = 0; i < total; i++)
        {
            int kolom = i % jumlahKolom;
            int baris = i / jumlahKolom;

            Vector3 pos = startPos + new Vector3(jarakX * kolom, 0, -jarakY * baris);
            Instantiate(objekCampuran[i], pos, Quaternion.identity);
        }
    }

    // Fungsi untuk mengacak list
    void Shuffle(List<GameObject> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int rand = Random.Range(i, list.Count);
            GameObject temp = list[i];
            list[i] = list[rand];
            list[rand] = temp;
        }
    }
}