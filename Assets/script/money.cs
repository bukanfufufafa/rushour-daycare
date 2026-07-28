using UnityEngine;
using TMPro;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager Instance;

    [Header("UI")]
    public TMP_Text moneyText;

    [Header("Konfigurasi")]
    public int uangPerKebutuhan = 10;

    private int totalUang = 0;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // hancurkan duplikat
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // supaya tidak hilang saat ganti scene
        }
    }

    void Start()
    {
        UpdateUI();
    }

    public void TambahUang(int jumlahKebutuhanTerpenuhi)
    {
        totalUang += jumlahKebutuhanTerpenuhi * uangPerKebutuhan;
        UpdateUI();
    }

    public void KurangiUang(int jumlah)
    {
        totalUang -= jumlah;
        if (totalUang < 0)
            totalUang = 0;

        UpdateUI();
    }

    void UpdateUI()
    {
        if (moneyText != null)
        {
            moneyText.text = $"{totalUang}";
        }
    }

    public int GetTotalUang()
    {
        return totalUang;
    }
}
