using UnityEngine;

public class DestroyDontDestroyObjects : MonoBehaviour
{
    public void DestroyByTag(string tag)
    {
        GameObject[] objs = GameObject.FindGameObjectsWithTag(tag);
        foreach (GameObject obj in objs)
        {
            Destroy(obj);
        }
    }

    public void DestroyAll()
    {
        DestroyByTag("Currency");
        DestroyByTag("furniturelevel");
    }
}
