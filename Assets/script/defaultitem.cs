using UnityEngine;

public class ItemDispenser : MonoBehaviour
{
    [Header("Prefab yang ingin dispawn (susu, pampers, dll)")]
    public GameObject itemPrefab;
    

    public string displayName = "Item"; // ← Tambahkan ini

    public string GetItemName()
    {
        return displayName;
    }
}
