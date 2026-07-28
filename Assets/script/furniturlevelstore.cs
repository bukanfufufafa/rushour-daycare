using UnityEngine;

public class FurnitureManager : MonoBehaviour
{
    public static FurnitureManager Instance;

    // Simpan progres upgrade dari semua furnitur
    public int[] furnitureLevels;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Update level furnitur tertentu
    public void SetLevel(int index, int level)
    {
        if (index >= 0 && index < furnitureLevels.Length)
        {
            furnitureLevels[index] = level;
        }
    }

    public int GetLevel(int index)
    {
        if (index >= 0 && index < furnitureLevels.Length)
        {
            return furnitureLevels[index];
        }
        return 0;
    }
}
