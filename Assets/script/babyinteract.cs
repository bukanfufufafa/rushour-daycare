using UnityEngine;

[RequireComponent(typeof(Collider))]
public class BabyInteraction : MonoBehaviour
{
    private BabyStateController baby;

    void Start()
    {
        baby = GetComponent<BabyStateController>();
    }

    // Script ini hanya menjaga bayi tetap punya BabyStateController
    // Tidak ada lagi logika tekan tombol di sini
}
