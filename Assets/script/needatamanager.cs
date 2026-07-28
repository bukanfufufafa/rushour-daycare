using System.Collections.Generic;
using UnityEngine;

public class GameDataManager : MonoBehaviour
{
    public static GameDataManager Instance;

    public List<BabyResultData> savedResults = new List<BabyResultData>();

    private void Awake()
    {
        // Singleton agar tidak duplikat saat pindah scene
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Agar tidak hilang saat ganti scene
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SaveResult(BabyResultData result)
    {
        savedResults.Add(result);
    }

    public void ClearAllData()
    {
        savedResults.Clear();
    }
}
