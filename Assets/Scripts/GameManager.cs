using System;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Timer Settings")]
    public float waktuGame = 60f;
    private float timer;
    private bool gameSelesai = false;

    [Header("UI")]
    public TMP_Text timerText;
    public GameObject panelSelesai;
    public GameObject panelGameOver;
    public GameObject[] bintangObjects; // 3 objek bintang

    private int uangTotal;
    private int uangBenar;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        timer = waktuGame;
        uangTotal = GameObject.FindGameObjectsWithTag("Uang").Length;
        uangBenar = 0;
        UpdateTimerUI();
    }

    void Update()
    {
        if (gameSelesai) return;

        timer -= Time.deltaTime;
        UpdateTimerUI();

        if (timer <= 0f)
        {
            timer = 0f;
            GameOver();
        }
    }

    public void UangBenar()
    {
        uangBenar++;
        if (uangBenar >= 6)
        {
            SelesaiGame();
        }
    }

    public void UangSalah()
    {
        timer -= 5f; // potong 5 detik
        if (timer < 0f) timer = 0f;
    }

    void SelesaiGame()
    {
        gameSelesai = true;
        panelSelesai.SetActive(true);

        if (timer >= waktuGame * 0.66f)
            TampilkanBintang(3);
        else if (timer >= waktuGame * 0.33f)
            TampilkanBintang(2);
        else
            TampilkanBintang(1);
    }

    void GameOver()
    {
        gameSelesai = true;
        panelGameOver.SetActive(true);
    }

    void TampilkanBintang(int jumlah)
    {
        for (int i = 0; i < bintangObjects.Length; i++)
        {
            bintangObjects[i].SetActive(i < jumlah);
        }
    }

    void UpdateTimerUI()
    {
        if (timerText != null)
            timerText.text = Mathf.CeilToInt(timer).ToString() + "s";
    }

    internal void OnUangDimasukkan(bool benar)
    {
        throw new NotImplementedException();
    }
}

//using UnityEngine;
//using UnityEngine.UI;
//using TMPro;

//public class GameManager : MonoBehaviour
//{
//    public static GameManager Instance;

//    public int totalUang = 10;
//    public float waktuGame = 60f;
//    private float waktuTersisa;

//    public TMP_Text timerText;
//    public GameObject panelSelesai;
//    public GameObject panelGagal;
//    public GameObject[] bintang; // 3 GameObject bintang

//    private int uangBenar = 0;
//    private bool gameSelesai = false;

//    void Awake()
//    {
//        if (Instance == null) Instance = this;
//    }

//    void Start()
//    {
//        waktuTersisa = waktuGame;
//        UpdateTimerUI();
//        panelSelesai.SetActive(false);
//        panelGagal.SetActive(false);
//        foreach (var b in bintang) b.SetActive(false);
//    }

//    void Update()
//    {
//        if (gameSelesai) return;

//        waktuTersisa -= Time.deltaTime;
//        UpdateTimerUI();

//        if (waktuTersisa <= 0f)
//        {
//            GameOver();
//        }
//    }

//    void UpdateTimerUI()
//    {
//        timerText.text = "Time: " + Mathf.CeilToInt(waktuTersisa).ToString() + "s";
//    }

//    public void UangBenar(GameObject uang)
//    {
//        uangBenar++;
//        Destroy(uang);

//        if (uangBenar >= totalUang)
//        {
//            Selesai();
//        }
//    }

//    public void UangSalah()
//    {
//        waktuTersisa -= 5f;
//        if (waktuTersisa < 0f) waktuTersisa = 0f;
//    }

//    void Selesai()
//    {
//        gameSelesai = true;
//        panelSelesai.SetActive(true);

//        if (waktuTersisa > 20f)
//        {
//            bintang[0].SetActive(true);
//            bintang[1].SetActive(true);
//            bintang[2].SetActive(true);
//        }
//        else if (waktuTersisa > 10f)
//        {
//            bintang[0].SetActive(true);
//            bintang[1].SetActive(true);
//        }
//        else
//        {
//            bintang[0].SetActive(true);
//        }
//    }

//    void GameOver()
//    {
//        gameSelesai = true;
//        panelGagal.SetActive(true);
//    }
//}


//using UnityEngine;
//using TMPro;
//using UnityEngine.UI;

//public class GameManager : MonoBehaviour
//{
//    public static GameManager Instance;

//    public float waktuSisa = 60f;
//    public TextMeshProUGUI timerText;

//    public GameObject panelGameOver;
//    public GameObject panelBintang;
//    public Image[] bintangImages;

//    private int uangBenar = 0;
//    private int totalUang = 10;

//    private bool gameSelesai = false;

//    void Awake()
//    {
//        Instance = this;
//    }

//    void Update()
//    {
//        if (gameSelesai) return;

//        waktuSisa -= Time.deltaTime;
//        if (waktuSisa <= 0)
//        {
//            waktuSisa = 0;
//            GameOver();
//        }

//        timerText.text = "Waktu: " + Mathf.CeilToInt(waktuSisa).ToString();
//    }

//    public void UangBenar(GameObject uang)
//    {
//        uangBenar++;
//        Destroy(uang);

//        if (uangBenar >= totalUang)
//        {
//            Selesai();
//        }
//    }

//    public void UangSalah(GameObject uang)
//    {
//        waktuSisa -= 5f; // pengurangan waktu jika salah
//        Destroy(uang);
//    }

//    void Selesai()
//    {
//        gameSelesai = true;
//        panelBintang.SetActive(true);

//        if (waktuSisa > 20) TampilkanBintang(3);
//        else if (waktuSisa > 10) TampilkanBintang(2);
//        else TampilkanBintang(1);
//    }

//    void GameOver()
//    {
//        gameSelesai = true;
//        panelGameOver.SetActive(true);
//    }

//    void TampilkanBintang(int jumlah)
//    {
//        for (int i = 0; i < bintangImages.Length; i++)
//        {
//            bintangImages[i].enabled = (i < jumlah);
//        }
//    }
//}

