using UnityEngine;
using System.Collections.Generic;

public class Bed : MonoBehaviour
{
    public List<Transform> sleepSlots = new List<Transform>(); // Daftar titik tidur
    private Dictionary<Transform, GameObject> slotOccupants = new Dictionary<Transform, GameObject>();

    void Start()
    {
        // Inisialisasi semua slot sebagai kosong
        foreach (Transform slot in sleepSlots)
        {
            slotOccupants[slot] = null;
        }
    }

    public bool TryPlaceBaby(GameObject baby)
    {
        foreach (Transform slot in sleepSlots)
        {
            if (slotOccupants[slot] == null)
            {
                // Tempatkan bayi
                baby.transform.SetParent(slot);
                baby.transform.localPosition = Vector3.zero;
                baby.transform.localRotation = Quaternion.identity;
                baby.transform.localScale = Vector3.one;

                slotOccupants[slot] = baby;
                return true;
            }
        }

        Debug.Log("Semua slot kasur penuh.");
        return false;
    }

    public void RemoveBaby(GameObject baby)
    {
        foreach (var pair in slotOccupants)
        {
            if (pair.Value == baby)
            {
                slotOccupants[pair.Key] = null;
                baby.transform.SetParent(null);
                return;
            }
        }
    }

    public bool HasBaby()
    {
        foreach (var occupant in slotOccupants.Values)
        {
            if (occupant != null) return true;
        }
        return false;
    }

    public GameObject GetFirstBaby()
    {
        foreach (var occupant in slotOccupants.Values)
        {
            if (occupant != null) return occupant;
        }
        return null;
    }
}
