using UnityEngine;

public class TrashBin : MonoBehaviour
{
    private void OnTriggerStay(Collider other)
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            PlayerItemCollector player = other.GetComponent<PlayerItemCollector>();
            if (player != null && player.IsHolding)
            {
                player.DestroyHeldObject();
            }
        }
    }
}

