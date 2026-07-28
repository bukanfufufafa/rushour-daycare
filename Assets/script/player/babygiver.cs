using UnityEngine;

public class PlayerBabyGiver : MonoBehaviour
{
    public PlayerItemCollector.PlayerType playerType = PlayerItemCollector.PlayerType.Player1;

    private BabyStateController nearbyBaby;
    private PlayerItemCollector itemCollector;

    void Start()
    {
        itemCollector = GetComponent<PlayerItemCollector>();
    }

    void Update()
    {
        KeyCode interactKey = (playerType == PlayerItemCollector.PlayerType.Player1) ? KeyCode.E : KeyCode.M;

        if (Input.GetKeyDown(interactKey) && itemCollector != null && nearbyBaby != null && itemCollector.IsHolding)
        {
            GameObject held = itemCollector.GetHeldObject();

            if (held.CompareTag("Milk") && nearbyBaby.IsNeeding(BabyStateController.BabyNeed.NeedMilk))
            {
                itemCollector.ForceDropWithoutPhysics();
                nearbyBaby.ReceiveMilk(held);
                RefreshBabyCollider();
            }
            else if (held.CompareTag("Diaper") && nearbyBaby.IsNeeding(BabyStateController.BabyNeed.DirtyDiaper))
            {
                nearbyBaby.FulfillNeed();
                itemCollector.DestroyHeldObject();

                RefreshBabyCollider();
            }
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Baby"))
        {
            nearbyBaby = other.GetComponent<BabyStateController>();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Baby"))
        {
            if (nearbyBaby != null && other.gameObject == nearbyBaby.gameObject)
                nearbyBaby = null;
        }
    }

    void RefreshBabyCollider()
    {
        Collider babyCol = nearbyBaby.GetComponent<Collider>();
        if (babyCol != null)
        {
            babyCol.enabled = false;
            babyCol.enabled = true;
        }
    }

    public bool IsNearBaby(out BabyStateController baby)
    {
        baby = nearbyBaby;
        return nearbyBaby != null;
    }
}
