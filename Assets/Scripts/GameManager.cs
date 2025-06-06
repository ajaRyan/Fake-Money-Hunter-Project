using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;


public class GameManager : MonoBehaviour
{
    public GameObject moneyPrefab;
    public Transform spawnParent;
    public int totalMoney = 10;
    public int totalFake = 3;

    public float timeLeft = 60f;
    public TMP_Text timerText;
    public GameObject resultPanel;
    public GameObject[] stars;

    public float spacingX = 10f;
    public float spacingY = -10f;
    public int columnPerRow = 5;
    public float startYOffset = 20f;

    private bool gameEnded = false;
    private int correctFake = 0;

    void Start()
    {
        SpawnAllMoney();
    }

    void Update()
    {
        if (gameEnded) return;

        timeLeft -= Time.deltaTime;
        timerText.text = Mathf.CeilToInt(timeLeft).ToString();

        if (timeLeft <= 0)
            EndGame();
        if (spawnParent.childCount == 0)
        {
            EndGame();
            if (correctFake < totalFake)
            {
                // Jika ada uang palsu yang tidak ditemukan
                resultPanel.GetComponentInChildren<TMP_Text>().text = "Waktu habis! Kamu gagal menemukan semua uang palsu.";
            }
            else
            {
                // Jika semua uang palsu ditemukan
                resultPanel.GetComponentInChildren<TMP_Text>().text = "Selamat! Kamu berhasil menemukan semua uang palsu.";
            }
        }
    }

    void EndGame()
    {
        gameEnded = true;
        resultPanel.SetActive(true);

        int shownStars = 0;
        if (timeLeft > 45) shownStars = 3;
        else if (timeLeft > 30) shownStars = 2;
        else if (timeLeft > 10) shownStars = 1;

        for (int i = 0; i < stars.Length; i++)
            stars[i].SetActive(i < shownStars);
    }

    void SpawnAllMoney()
    {
        List<int> fakeIndexes = new List<int>();
        while (fakeIndexes.Count < totalFake)
        {
            int rand = Random.Range(0, totalMoney);
            if (!fakeIndexes.Contains(rand))
                fakeIndexes.Add(rand);
        }

        
        for (int i = 0; i < totalMoney; i++)
        {
            GameObject money = Instantiate(moneyPrefab, spawnParent);

            int row = i / columnPerRow;
            int column = i % columnPerRow;

            float startX = -(columnPerRow - 1) * spacingX / 2f;
            float x = startX + column * spacingX;
            float y = row * spacingY + startYOffset;

            money.transform.localPosition = new Vector3(x, y, 0);

            MoneyItemLV3 item = money.GetComponent<MoneyItemLV3>();
            item.moneyTag = fakeIndexes.Contains(i) ? "FakeMoney" : "RealMoney";
        }
    }


    public void Penalize()
    {
        timeLeft -= 5f;
        if (timeLeft < 0) timeLeft = 0;
    }
}