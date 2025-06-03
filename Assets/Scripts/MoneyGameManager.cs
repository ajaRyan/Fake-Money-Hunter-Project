using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MoneyGameManager : MonoBehaviour
{
    [Header("Prefabs & Spawn")]
    public GameObject uangAsliPrefab;
    public GameObject uangPalsuPrefab;
    public Transform leftSpawnPoint;
    public Transform rightSpawnPoint;

    [Header("Timer & Game Rules")]
    public float totalTime = 90f;
    public float timePenalty = 5f;
    private float currentTime;

    private int spawnCount = 0;
    private int maxSpawn = 10;
    private int mistakes = 0;

    [Header("UI")]
    public TMP_Text timerText;
    public GameObject panelMenang;
    public GameObject panelKalah;
    public GameObject[] bintangObjects;

    private GameObject currentUang1;
    private GameObject currentUang2;

    void Start()
    {
        currentTime = totalTime;
        Time.timeScale = 1;
        SpawnUang();
    }

    void Update()
    {
        if (currentTime > 0)
        {
            currentTime -= Time.deltaTime;
            timerText.text = Mathf.CeilToInt(currentTime).ToString();
        }
        else
        {
            EndGame(false);
        }
    }

    void SpawnUang()
    {
        if (spawnCount >= maxSpawn)
        {
            EndGame(mistakes < 3);
            return;
        }

        bool asliKiri = Random.value > 0.5f;

        currentUang1 = Instantiate(asliKiri ? uangAsliPrefab : uangPalsuPrefab, leftSpawnPoint.position, Quaternion.identity);
        currentUang2 = Instantiate(asliKiri ? uangPalsuPrefab : uangAsliPrefab, rightSpawnPoint.position, Quaternion.identity);

        currentUang1.AddComponent<MoneyItem>().Setup(this, asliKiri);
        currentUang2.AddComponent<MoneyItem>().Setup(this, !asliKiri);

        spawnCount++;
    }

    public void OnUangClicked(bool isAsli, GameObject clickedObj)
    {
        Outline outline = clickedObj.GetComponent<Outline>();
        if (outline == null)
        {
            outline = clickedObj.AddComponent<Outline>();
            outline.effectDistance = new Vector2(5, 5);
        }

        if (!isAsli)
        {
            // Salah
            mistakes++;
            currentTime -= timePenalty;
            outline.effectColor = Color.red;
        }
        else
        {
            // Benar
            outline.effectColor = Color.green;
        }

        Destroy(currentUang1);
        Destroy(currentUang2);

        Invoke(nameof(SpawnUang), 0.5f);
    }

    void EndGame(bool menang)
    {
        Time.timeScale = 0;

        if (menang)
        {
            panelMenang.SetActive(true);
            ShowStars();
        }
        else
        {
            panelKalah.SetActive(true);
        }
    }

    void ShowStars()
    {
        int stars = 0;
        if (currentTime >= 70) stars = 3;
        else if (currentTime >= 40) stars = 2;
        else if (currentTime >= 20) stars = 1;
        else stars = 0;

        for (int i = 0; i < bintangObjects.Length; i++)
        {
            bintangObjects[i].SetActive(i < stars);
        }
    }
}