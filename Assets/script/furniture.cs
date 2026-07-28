using UnityEngine;
using TMPro;
using System.Diagnostics;

public class FurnitureUpgradePoint : MonoBehaviour
{
    [Header("ID Furnitur (atur manual di Inspector)")]
    public int furnitureID;
    public string furniturename;

    [Header("Upgrade Settings")]
    public GameObject[] upgradeLevels;
    public int[] upgradePrices;
    public int currentUpgradeIndex = 0;

    [Header("Posisi Spawn Objek Upgrade")]
    public Transform heldPoint;

    [Header("Interaksi")]
    public float interactionRadius = 2f;
    [Header("Player1")]
    public TMP_Text interactionText;
    [Header("Player2")]
    public TMP_Text interactionText2;

    private GameObject currentObject;
    [SerializeField] private bool sedangDipakai = false;
    [SerializeField] private bool playerInRange = false;
    [SerializeField] private bool player1in = false;
    [SerializeField] private bool player2in = false;
    public AudioSource cashsound;
    void Start()
    {
        if (FurnitureManager.Instance != null)
        {
            currentUpgradeIndex = FurnitureManager.Instance.GetLevel(furnitureID);
        }

        SpawnUpgradeLevel(currentUpgradeIndex);

        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
        if (interactionText2 != null)
            interactionText2.gameObject.SetActive(false);
       
    }

    void Update()
    {
        CheckUsageStatus(); // Cek apakah prefab sedang dipakai

        
        if (playerInRange && Input.GetKeyDown(KeyCode.Q) && player1in == true)
        {
            bool success = Upgrade();
            if (success && interactionText != null)
            {
                cashsound.Play();
            }
               
        }
        else if (playerInRange && Input.GetKeyDown(KeyCode.N) && player2in == true)
        {
            bool success = Upgrade();
            if (success && interactionText2 != null)
            {
                cashsound.Play();
            }
                
        }
    }

    void SpawnUpgradeLevel(int index)
    {
        if (heldPoint == null || upgradeLevels.Length == 0 || index >= upgradeLevels.Length) return;

        if (currentObject != null)
            Destroy(currentObject);

        currentObject = Instantiate(upgradeLevels[index], heldPoint.position, heldPoint.rotation, heldPoint);

        CheckUsageStatus(); // Cek status penggunaan setelah spawn
    }

    void CheckUsageStatus()
    {
        sedangDipakai = false;

        if (currentObject == null) return;

        // Cari semua komponen di cucu
        ToySpot[] toySpots = currentObject.GetComponentsInChildren<ToySpot>(true);
        foreach (ToySpot toySpot in toySpots)
        {
            if (toySpot.HasBaby())
            {
                sedangDipakai = true;
                return;
            }
        }

        Bed[] beds = currentObject.GetComponentsInChildren<Bed>(true);
        foreach (Bed bed in beds)
        {
            if (bed.HasBaby())
            {
                sedangDipakai = true;
                return;
            }
        }
    }

    public bool CanBeUpgraded()
    {
        return !sedangDipakai && currentUpgradeIndex < upgradeLevels.Length - 1;
    }

    public string GetUpgradeMessage()
    {
        if (CanBeUpgraded() && currentUpgradeIndex == 0)
        {
            int nextLevel = currentUpgradeIndex + 1;
            int price = upgradePrices.Length > nextLevel ? upgradePrices[nextLevel] : 0;
            return $"Buy {furniturename} - {price} Coins";
        }
        else if(CanBeUpgraded() && currentUpgradeIndex > 0)
        {
            int nextLevel = currentUpgradeIndex + 1;
            int price = upgradePrices.Length > nextLevel ? upgradePrices[nextLevel] : 0;
            return $"Upgrade {furniturename} - {price} Coins";
        }
        else
        {
            return "Can't Upgrade this right now";
        }
    }

    public bool Upgrade()
    {
        if (CanBeUpgraded())
        {
            int nextLevel = currentUpgradeIndex + 1;
            int harga = upgradePrices.Length > nextLevel ? upgradePrices[nextLevel] : 0;

            if (MoneyManager.Instance.GetTotalUang() >= harga)
            {
                MoneyManager.Instance.KurangiUang(harga);
                currentUpgradeIndex = nextLevel;
                SpawnUpgradeLevel(currentUpgradeIndex);
                // Mengubah hanya Y di localPosition
               

                // Simpan progres ke manager
                if (FurnitureManager.Instance != null)
                    FurnitureManager.Instance.SetLevel(furnitureID, currentUpgradeIndex);

                return true;
            }
        }
        return false;
    }

    public void SetSedangDipakai(bool status)
    {
        sedangDipakai = status;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            player1in = true;
            if (interactionText != null)
            {
                interactionText.text = GetUpgradeMessage();
                interactionText.gameObject.SetActive(true);
            }
        }
        else if (other.CompareTag("Player2"))
        {
            playerInRange = true;
            player2in = true;
            if (interactionText2 != null)
            {
                interactionText2.text = GetUpgradeMessage();
                interactionText2.gameObject.SetActive(true);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            player1in = false;
            if (interactionText != null)
                interactionText.gameObject.SetActive(false);
        }
        else if (other.CompareTag("Player2"))
        {
            playerInRange = false;
            player2in = false;
            if (interactionText2 != null)
                interactionText2.gameObject.SetActive(false);
        }
    }
}
