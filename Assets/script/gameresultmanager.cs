using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameOverController : MonoBehaviour
{
    public static GameOverController Instance { get; private set; }

    [Header("Panel Game Over")]
    public GameObject gameOverPanel;

    [Header("Spawner Bayi")]
    public ScheduledBabySpawner babySpawner;

    [Header("Nama Bayi (Manual di Inspector)")]
    public List<string> babyNames = new();

    [Header("Panel Data Bayi (Drag Manual)")]
    public List<BabyDataPanel> babyDataPanels = new();

    [Header("Bintang Penilaian")]
    public Image star1;
    public Image star2;
    public Image star3;
    public Sprite starOn;
    public Sprite starOff;

    [Header("Teks Caption")]
    public TMP_Text captionText;
    public TMP_Text subCaptionText;

    [Header("Isi Caption Manual (Inspector)")]
    [TextArea] public string captionBintang1;
    [TextArea] public string captionBintang2;
    [TextArea] public string captionBintang3;

    [TextArea] public string subCaptionBintang1;
    [TextArea] public string subCaptionBintang2;
    [TextArea] public string subCaptionBintang3;

    private bool gameOverTriggered = false;
    private List<BabyResultData> resultDataList = new();
    public GameObject music;
    public AudioSource bad;
    public AudioSource good;


    public void Start()
    {
        
    }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Update()
    {
        if (gameOverTriggered || babySpawner == null) return;

        List<GameObject> babies = babySpawner.spawnedBabies;
        bool allGone = babies.TrueForAll(b => b == null);

        if (allGone && babies.Count > 0)
        {
            music.SetActive(false);
            TriggerGameOver();
        }
    }

    public void SaveBabyResult(GameObject babyObj, int happiness, Dictionary<BabyStateController.BabyNeed, bool> needs)
    {
        if (babySpawner == null) return;

        int index = babySpawner.spawnedBabies.IndexOf(babyObj);
        string babyName = (index >= 0 && index < babyNames.Count) ? babyNames[index] : $"Baby {index + 1}";

        resultDataList.Add(new BabyResultData(babyName, happiness, needs));
    }

    /// <summary>
    /// Mengembalikan semua data hasil bayi untuk digunakan oleh komponen lain
    /// </summary>
    public List<BabyResultData> GetResults()
    {
        return resultDataList;
    }

    void TriggerGameOver()
    {
        gameOverTriggered = true;
        gameOverPanel.SetActive(true);

        for (int i = 0; i < babyDataPanels.Count; i++)
        {
            BabyDataPanel panel = babyDataPanels[i];
            if (i < resultDataList.Count)
            {
                panel.ShowData(resultDataList[i]);
            }
            else
            {
                string fallbackName = (i < babyNames.Count) ? babyNames[i] : $"Baby {i + 1}";
                panel.ShowData(new BabyResultData(fallbackName, 0, new()));
            }
        }

        // Hitung jumlah kebutuhan terpenuhi total
        int totalFulfilled = 0;
        foreach (var result in resultDataList)
        {
            foreach (var need in result.fulfilledNeeds.Values)
            {
                if (need) totalFulfilled++;
            }
        }

        // Hitung rata-rata happiness
        int totalHappiness = 0;
        int count = resultDataList.Count;
        foreach (var result in resultDataList)
            totalHappiness += result.happiness;

        float average = (count > 0) ? (float)totalHappiness / count : 0f;

        int starCount = 0;

        if (average >= 70f) starCount = 3;
        else if (average >= 40f) starCount = 2;
        else if (average > 0f) starCount = 1;

        // Kalau semua kebutuhan tidak terpenuhi → tetap kasih bintang 1
        if (totalFulfilled == 0)
            starCount = 1;

        // Update sprite bintang
        if (star1 != null) star1.sprite = (starCount >= 1) ? starOn : starOff;
        if (star2 != null) star2.sprite = (starCount >= 2) ? starOn : starOff;
        if (star3 != null) star3.sprite = (starCount >= 3) ? starOn : starOff;

        // Update caption
        if (captionText != null && subCaptionText != null)
        {
            switch (starCount)
            {
                case 1:
                    bad.Play();
                    captionText.text = captionBintang1;
                    subCaptionText.text = subCaptionBintang1;
                    break;
                case 2:
                    good.Play();
                    captionText.text = captionBintang2;
                    subCaptionText.text = subCaptionBintang2;
                    break;
                case 3:
                    good.Play();
                    captionText.text = captionBintang3;
                    subCaptionText.text = subCaptionBintang3;
                    break;
                default:
                    captionText.text = "";
                    subCaptionText.text = "";
                    break;
            }
        }

        // Tampilkan ringkasan
        FulfillmentSummaryDisplay summary = FindObjectOfType<FulfillmentSummaryDisplay>();
        if (summary != null)
            summary.ShowSummary();
    }

}
