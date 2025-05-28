using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public float timeRemaining = 60f;
    public TMP_Text timeText;

    public int targetUangAsli = 6;
    public int targetUangPalsu = 4;

    private int uangAsliBenar = 0;
    private int uangPalsuBenar = 0;

    private bool gameEnded = false;

    [Header("UI Panel")]
    public GameObject panelMenang;
    public GameObject panelKalah;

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

        if (uangAsliBenar >= targetUangAsli && uangPalsuBenar >= targetUangPalsu)
        {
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

    void WinGame()
    {
        gameEnded = true;
        panelMenang.SetActive(true);
        Debug.Log("MENANG!");
    }

    void GameOver()
    {
        gameEnded = true;
        panelKalah.SetActive(true);
        Debug.Log("GAME OVER!");
    }
}

