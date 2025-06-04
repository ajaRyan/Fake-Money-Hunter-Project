//using UnityEngine;
//using UnityEngine.UI;
//using TMPro;

//public class GameManager : MonoBehaviour
//{
//    public static GameManager Instance;

//    public float timeRemaining = 60f;
//    public TMP_Text timeText;

//    public int targetUangAsli = 6;
//    public int targetUangPalsu = 4;

//    private int uangAsliBenar = 0;
//    private int uangPalsuBenar = 0;

//    private bool gameEnded = false;

//    [Header("UI Panel")]
//    public GameObject panelMenang;
//    public GameObject panelKalah;

//    private void Awake()
//    {
//        if (Instance == null)
//            Instance = this;
//    }

//    void Update()
//    {
//        if (gameEnded) return;

//        timeRemaining -= Time.deltaTime;
//        timeRemaining = Mathf.Max(0, timeRemaining);
//        timeText.text = "Waktu: " + Mathf.CeilToInt(timeRemaining).ToString();

//        if (timeRemaining <= 0)
//        {
//            GameOver();
//        }

//        if (uangAsliBenar >= targetUangAsli && uangPalsuBenar >= targetUangPalsu)
//        {
//            WinGame();
//        }
//    }

//    public void TambahUang(bool isAsli)
//    {
//        if (isAsli)
//            uangAsliBenar++;
//        else
//            uangPalsuBenar++;
//    }

//    public void KurangiWaktu(float detik)
//    {
//        timeRemaining -= detik;
//        if (timeRemaining <= 0)
//        {
//            timeRemaining = 0;
//            GameOver();
//        }
//    }

//    void WinGame()
//    {
//        gameEnded = true;
//        panelMenang.SetActive(true);
//        Debug.Log("MENANG!");
//    }

//    void GameOver()
//    {
//        gameEnded = true;
//        panelKalah.SetActive(true);
//        Debug.Log("GAME OVER!");
//    }
//}

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManagerLVL2 : MonoBehaviour
{
    public static GameManagerLVL2 Instance;

    public float timeRemaining = 60f;
    public TMP_Text timeText;

    public int targetUangAsli = 6;
    public int targetUangPalsu = 4;
    public int maxKesalahan = 3;

    private int uangAsliBenar = 0;
    private int uangPalsuBenar = 0;
    private int jumlahKesalahan = 0;

    private bool gameEnded = false;

    [Header("UI Panel")]
    public GameObject panelMenang;
    public GameObject panelKalah;

    [Header("Bintang")]
    public GameObject bintang1;
    public GameObject bintang2;
    public GameObject bintang3;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    void Update()
    {
        if (gameEnded) return;

        timeRemaining -= Time.deltaTime;
        timeRemaining = Mathf.Max(0, timeRemaining);
        timeText.text = "Waktu: " + Mathf.CeilToInt(timeRemaining).ToString();

        if (timeRemaining <= 0)
        {
            GameOver();
        }

        int totalUangMasuk = uangAsliBenar + uangPalsuBenar + jumlahKesalahan;
        if (totalUangMasuk >= (targetUangAsli + targetUangPalsu))
        {
            if (jumlahKesalahan >= maxKesalahan)
                GameOver();
            else
                WinGame();
        }
    }

    public void TambahUang(bool isAsli)
    {
        if (isAsli)
            uangAsliBenar++;
        else
            uangPalsuBenar++;
    }

    public void KurangiWaktu(float detik)
    {
        timeRemaining -= detik;
        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
            GameOver();
        }
    }

    public void TambahKesalahan()
    {
        jumlahKesalahan++;
        if (jumlahKesalahan >= maxKesalahan)
        {
            GameOver();
        }
    }

    void WinGame()
    {
        gameEnded = true;
        panelMenang.SetActive(true);
        Debug.Log("MENANG!");

        if (timeRemaining >= 70)
        {
            bintang1.SetActive(true);
            bintang2.SetActive(true);
            bintang3.SetActive(true);
        }
        else if (timeRemaining >= 40)
        {
            bintang1.SetActive(true);
            bintang2.SetActive(true);
        }
        else if (timeRemaining >= 20)
        {
            bintang1.SetActive(true);
        }
        // <10 = 0 bintang (tidak aktif)
    }

    void GameOver()
    {
        gameEnded = true;
        panelKalah.SetActive(true);
        Debug.Log("GAME OVER!");
    }
}