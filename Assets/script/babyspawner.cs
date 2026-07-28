using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScheduledBabySpawner : MonoBehaviour
{
    [Header("Daftar Prefab Bayi")]
    public List<GameObject> babyPrefabs = new List<GameObject>();

    [Header("Waktu spawn masing-masing bayi (detik)")]
    public List<float> spawnDelays = new List<float>();

    [Header("Titik spawn bayi")]
    public Transform spawnPoint;

    [Header("List Bayi yang Telah Di-Spawn (Diakses oleh GameOverController)")]
    public List<GameObject> spawnedBabies = new List<GameObject>(); // DITAMBAHKAN

    private Queue<GameObject> spawnQueue = new Queue<GameObject>();
    private Queue<float> delayQueue = new Queue<float>();

    [Header("Hasil Akhir Tiap Bayi")]
    public List<BabyResultData> babyResults = new();


    private GameObject currentSpawnedBaby = null;
    private bool playerInSpawnerArea = false;

    void Start()
    {
        for (int i = 0; i < Mathf.Min(babyPrefabs.Count, spawnDelays.Count); i++)
        {
            spawnQueue.Enqueue(babyPrefabs[i]);
            delayQueue.Enqueue(spawnDelays[i]);
        }

        StartCoroutine(SpawnBabyRoutine());
    }

    private IEnumerator SpawnBabyRoutine()
    {
        while (spawnQueue.Count > 0)
        {
            float delay = delayQueue.Dequeue();
            yield return new WaitForSeconds(delay);

            // Tunggu sampai bayi sebelumnya sudah diambil
            while (currentSpawnedBaby != null)
                yield return null;

            // Tunggu sampai player benar-benar meninggalkan area spawner
            while (playerInSpawnerArea)
                yield return null;

            GameObject babyToSpawn = spawnQueue.Dequeue();
            currentSpawnedBaby = Instantiate(babyToSpawn, spawnPoint.position, spawnPoint.rotation);

            // Tambahkan ke daftar semua bayi
            spawnedBabies.Add(currentSpawnedBaby); // DITAMBAHKAN
        }
    }

    void Update()
    {
        // Deteksi jika bayi sudah diambil (bukan di posisi spawn lagi)
        if (currentSpawnedBaby != null && Vector3.Distance(currentSpawnedBaby.transform.position, spawnPoint.position) > 0.5f)
        {
            currentSpawnedBaby = null;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInSpawnerArea = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInSpawnerArea = false;
        }
    }

    public void SaveBabyData(GameObject babyObject)
    {
        if (babyObject == null) return;

        var controller = babyObject.GetComponent<BabyStateController>();
        if (controller == null) return;

        Dictionary<BabyStateController.BabyNeed, bool> fulfilledMap = new();

        // Cek kebutuhan yang bisa dipenuhi
        var needsToCheck = new BabyStateController.BabyNeed[]
        {
        BabyStateController.BabyNeed.NeedMilk,
        BabyStateController.BabyNeed.DirtyDiaper,
        BabyStateController.BabyNeed.NeedToy,
        BabyStateController.BabyNeed.WantSleep,
        };

        foreach (var need in needsToCheck)
        {
            bool fulfilled = controller.HasFulfilled(need);
            fulfilledMap.Add(need, fulfilled);
        }

        BabyResultData result = new BabyResultData(
            babyObject.name.Replace("(Clone)", "").Trim(),
            controller.GetHappiness(),
            fulfilledMap
        );

        babyResults.Add(result);
    }

}
