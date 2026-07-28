using UnityEngine;
using System.Collections.Generic;

public class PlayerItemCollector : MonoBehaviour
{
    public enum PlayerType { Player1, Player2 }
    public PlayerType playerType = PlayerType.Player1; // default Player1

    public Transform holdPoint;
    public GameObject heldObject = null;
    private GameObject objectToPickup = null;
    private bool heldFromDispenser = false;

    private bool inTrashArea = false;
    private ItemDispenser currentDispenser = null;
    private Bed currentBed = null;
    private ToySpot currentToySpot = null;

    private List<GameObject> puddlesInRange = new List<GameObject>();

    public bool IsHolding => heldObject != null;

    void Update()
    {
        // Tentukan tombol interaksi sesuai player
        KeyCode interactKey = (playerType == PlayerType.Player1) ? KeyCode.E : KeyCode.M;

        if (Input.GetKeyDown(interactKey))
        {
            // Membersihkan puddle dengan sapu
            if (heldObject != null && heldObject.CompareTag("Broom") && puddlesInRange.Count > 0)
            {
                for (int i = puddlesInRange.Count - 1; i >= 0; i--)
                {
                    if (puddlesInRange[i] != null)
                    {
                        Destroy(puddlesInRange[i]);
                        Debug.Log("Puddle dibersihkan dengan sapu!");
                    }
                    puddlesInRange.RemoveAt(i);
                }
                return;
            }

            // Ambil objek
            if (heldObject == null && objectToPickup != null)
            {
                SetHeldObject(objectToPickup, false);
                objectToPickup = null;
            }
            // Ambil dari dispenser
            else if (heldObject == null && currentDispenser != null)
            {
                GameObject spawnedItem = Instantiate(currentDispenser.itemPrefab);
                SetHeldObject(spawnedItem, true);
            }
            // Buang ke tempat sampah
            else if (heldObject != null && heldFromDispenser && inTrashArea)
            {
                DestroyHeldObject();
            }
            // Letakkan bayi di kasur
            else if (heldObject != null && currentBed != null && heldObject.CompareTag("Baby"))
            {
                BabyStateController baby = heldObject.GetComponent<BabyStateController>();
                if (baby != null && baby.IsNeeding(BabyStateController.BabyNeed.WantSleep))
                {
                    if (currentBed.TryPlaceBaby(heldObject))
                    {
                        baby.FulfillNeed();
                        ResetPhysics(heldObject);
                        heldObject = null;
                        heldFromDispenser = false;
                    }
                    else Debug.Log("Kasur penuh.");
                }
                else Debug.Log("Bayi belum mengantuk.");
            }
            // Letakkan bayi di tempat main
            else if (heldObject != null && currentToySpot != null && heldObject.CompareTag("Baby"))
            {
                BabyStateController baby = heldObject.GetComponent<BabyStateController>();
                if (baby != null && baby.IsNeeding(BabyStateController.BabyNeed.NeedToy))
                {
                    if (currentToySpot.TryPlaceBaby(heldObject))
                    {
                        baby.FulfillNeed();
                        ResetPhysics(heldObject);
                        heldObject = null;
                        heldFromDispenser = false;
                    }
                    else Debug.Log("Tempat mainan penuh.");
                }
                else Debug.Log("Bayi belum ingin bermain.");
            }
            else if (heldObject != null && !heldFromDispenser)
            {
                DropHeldObject();
            }
        }
    }

    public GameObject GetHeldObject()
    {
        return heldObject;
    }

    public void SetHeldObject(GameObject obj, bool fromDispenser)
    {
        var baby = obj.GetComponent<BabyStateController>();
        if (baby != null)
        {
            if (!baby.CanBePickedUp())
            {
                Debug.Log("Bayi tidak bisa diambil.");
                return;
            }

            // ✅ Cek kalau bayi masih dipegang player lain
            PlayerItemCollector previousHolder = obj.GetComponentInParent<PlayerItemCollector>();
            if (previousHolder != null && previousHolder != this)
            {
                Debug.Log($"{previousHolder.playerType} kehilangan bayinya karena direbut {playerType}");
                previousHolder.ForceDropWithoutPhysics();
            }

            // Kalau bayi ada di kasur / tempat main, lepaskan dulu
            Bed bed = obj.transform.parent?.GetComponentInParent<Bed>();
            if (bed != null) bed.RemoveBaby(obj);

            ToySpot toySpot = obj.transform.parent?.GetComponentInParent<ToySpot>();
            if (toySpot != null) toySpot.RemoveBaby(obj);
        }

        // ✅ Kalau sapu, pastikan langsung kosongkan dari player lain
        if (obj.CompareTag("Broom"))
        {
            PlayerItemCollector previousHolder = obj.GetComponentInParent<PlayerItemCollector>();
            if (previousHolder != null && previousHolder != this)
            {
                Debug.Log($"{previousHolder.playerType} kehilangan sapu karena direbut {playerType}");
                previousHolder.ForceDropWithoutPhysics();
            }
        }

        // Set jadi pegangan player ini
        heldObject = obj;
        heldFromDispenser = fromDispenser;

        heldObject.transform.SetParent(holdPoint);
        heldObject.transform.localPosition = Vector3.zero;
        heldObject.transform.localRotation = Quaternion.identity;

        ApplyCarryPhysics(heldObject);
    }


    public void DestroyHeldObject()
    {
        if (heldObject != null)
        {
            ResetPhysics(heldObject);
            Destroy(heldObject);
            heldObject = null;
            heldFromDispenser = false;
        }
    }

    public void DropHeldObject()
    {
        if (heldObject != null)
        {
            heldObject.transform.SetParent(null);
            ResetPhysics(heldObject);
            heldObject = null;
            heldFromDispenser = false;
        }
    }

    public void ForceDropWithoutPhysics()
    {
        if (heldObject != null)
        {
            heldObject.transform.SetParent(null);
            ResetPhysics(heldObject);
            heldObject = null;
            heldFromDispenser = false;
        }
    }

    private void ApplyCarryPhysics(GameObject obj)
    {
        if (obj.TryGetComponent(out Collider col))
        {
            col.enabled = true;
            col.isTrigger = true;
        }

        if (obj.TryGetComponent(out Rigidbody rb))
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }

    private void ResetPhysics(GameObject obj)
    {
        if (obj.TryGetComponent(out Collider col))
        {
            col.enabled = true;
            col.isTrigger = false;
        }

        if (obj.TryGetComponent(out Rigidbody rb))
        {
            rb.isKinematic = false;
            rb.useGravity = true;
        }

        // Reset rotasi semua sumbu ke 0
        Vector3 rot = obj.transform.rotation.eulerAngles;
        rot.x = 0f;
        rot.z = 0f;
        obj.transform.rotation = Quaternion.Euler(rot);
    }

    private void OnTriggerEnter(Collider other)
    {
        if ((other.CompareTag("Pickup") || other.CompareTag("Baby") || other.CompareTag("Broom")) && heldObject == null)
            objectToPickup = other.gameObject;

        if (other.CompareTag("Dispenser"))
            currentDispenser = other.GetComponent<ItemDispenser>();

        if (other.CompareTag("Trash"))
            inTrashArea = true;

        if (other.CompareTag("Bed"))
            currentBed = other.GetComponent<Bed>();

        if (other.CompareTag("ToySpot"))
            currentToySpot = other.GetComponent<ToySpot>();

        if (other.CompareTag("Puddle") && !puddlesInRange.Contains(other.gameObject))
            puddlesInRange.Add(other.gameObject);
    }

    private void OnTriggerExit(Collider other)
    {
        if ((other.CompareTag("Pickup") || other.CompareTag("Baby") || other.CompareTag("Broom")) && objectToPickup == other.gameObject)
            objectToPickup = null;

        if (other.CompareTag("Dispenser") && other.GetComponent<ItemDispenser>() == currentDispenser)
            currentDispenser = null;

        if (other.CompareTag("Trash"))
            inTrashArea = false;

        if (other.CompareTag("Bed") && other.GetComponent<Bed>() == currentBed)
            currentBed = null;

        if (other.CompareTag("ToySpot") && other.GetComponent<ToySpot>() == currentToySpot)
            currentToySpot = null;

        if (other.CompareTag("Puddle") && puddlesInRange.Contains(other.gameObject))
            puddlesInRange.Remove(other.gameObject);
    }

    public bool HasPickupObject(out GameObject obj)
    {
        obj = objectToPickup;
        return objectToPickup != null;
    }

    public bool HasPuddleInRange()
    {
        return puddlesInRange.Count > 0;
    }

    public bool IsFromDispenser()
    {
        return heldFromDispenser;
    }

    public bool IsInTrashArea()
    {
        return inTrashArea;
    }

    public bool IsNearDispenser()
    {
        return currentDispenser != null;
    }

    public bool IsNearBed()
    {
        return currentBed != null;
    }

    public bool IsNearToySpot()
    {
        return currentToySpot != null;
    }

    public ItemDispenser GetCurrentDispenser()
    {
        return currentDispenser;
    }

}
