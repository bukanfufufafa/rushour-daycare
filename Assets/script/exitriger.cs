using UnityEngine;

public class BabyExitTrigger : MonoBehaviour
{
    
    public AudioSource audiosource;
    public void Start()
    {
        
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Baby"))
        {
            BabyStateController baby = other.GetComponent<BabyStateController>();

            // Cek jika bayi benar-benar sudah siap pulang
            if (baby != null && baby.IsGoingHome())
            {
                int happiness = baby.GetHappiness();
                var needData = baby.GetFulfilledDictionary();

                // 💰 Hitung jumlah kebutuhan yang terpenuhi
                int jumlahKebutuhanTerpenuhi = 0;
                foreach (var entry in needData)
                {
                    if (entry.Value)
                        jumlahKebutuhanTerpenuhi++;
                }

                // 💰 Tambahkan uang ke MoneyManager
                if (MoneyManager.Instance != null)
                {
                    audiosource.Play();
                    MoneyManager.Instance.TambahUang(jumlahKebutuhanTerpenuhi);
                }

                // ✅ Simpan hasil ke GameOverController
                if (GameOverController.Instance != null)
                {
                    GameOverController.Instance.SaveBabyResult(other.gameObject, happiness, needData);
                }

                // (Opsional) Simpan ke ScheduledBabySpawner jika digunakan
                ScheduledBabySpawner spawner = FindObjectOfType<ScheduledBabySpawner>();
                if (spawner != null)
                {
                    spawner.SaveBabyData(other.gameObject);
                }

                // 🧹 Hapus objek bayi dari scene
                Destroy(other.gameObject);
            }
        }
    }
}
