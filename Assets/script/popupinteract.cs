using UnityEngine;
using TMPro;

public class InteractionPopupUI : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text popupText;
    public GameObject iconObject;

    [Header("Referensi")]
    public PlayerItemCollector itemCollector;
    public PlayerBabyGiver babyGiver;

    void Update()
    {
        if (itemCollector == null)
        {
            HidePopup();
            return;
        }

        string message = "";
        GameObject heldObject = itemCollector.GetHeldObject();

        // 1. Bersihkan puddle
        if (heldObject != null && heldObject.CompareTag("Broom") && itemCollector.HasPuddleInRange())
        {
            message = "Clean Puddle";
        }
        // 2. Ambil objek langsung
        else if (heldObject == null && itemCollector.HasPickupObject(out GameObject pickup))
        {
            switch (pickup.tag)
            {
                case "Baby": message = "Grab Toddler"; break;
                case "Milk": message = "Grab Milk"; break;
                case "Broom": message = "Grab Mop"; break;
                case "Diaper": message = "Grab Diaper"; break;
                default: message = "Grab Object"; break;
            }
        }
        // 3. Ambil dari dispenser
        else if (heldObject == null && itemCollector.IsNearDispenser())
        {
            var dispenser = itemCollector.GetCurrentDispenser();
            if (dispenser != null)
                message = "Get " + dispenser.GetItemName();
        }
        // 4. Buang ke tempat sampah
        else if (heldObject != null && itemCollector.IsFromDispenser() && itemCollector.IsInTrashArea())
        {
            string itemName = heldObject.name.Replace("(Clone)", "").Trim();
            message = "Throw Away " + itemName;
        }
        // 5. Letakkan bayi di kasur
        else if (heldObject != null && heldObject.CompareTag("Baby") && itemCollector.IsNearBed())
        {
            message = "Put Baby to Bed";
        }
        // 6. Letakkan bayi di tempat main
        else if (heldObject != null && heldObject.CompareTag("Baby") && itemCollector.IsNearToySpot())
        {
            message = "Place Baby on Toy";
        }
        // 7. Interaksi bayi (baik pegang item atau tidak)
        else if (babyGiver != null && babyGiver.IsNearBaby(out BabyStateController baby))
        {
            if (heldObject != null)
            {
                if (heldObject.CompareTag("Milk") && baby.IsNeeding(BabyStateController.BabyNeed.NeedMilk))
                    message = "Give Milk";
                else if (heldObject.CompareTag("Diaper") && baby.IsNeeding(BabyStateController.BabyNeed.DirtyDiaper))
                    message = "Change Diaper";
            }
            else
            {
                message = "Interact with Baby";
            }
        }

        // 8. Fallback → tetap munculkan "Interact (E)" kalau ada area interaksi
        

        // Tampilkan atau sembunyikan popup
        if (string.IsNullOrEmpty(message))
            HidePopup();
        else
            ShowPopup(message);
    }

    void ShowPopup(string text)
    {
        if (popupText != null)
        {
            popupText.text = text;
            popupText.enabled = true;
        }

        if (iconObject != null)
            iconObject.SetActive(true);
    }

    void HidePopup()
    {
        if (popupText != null)
        {
            popupText.text = "";
            popupText.enabled = false;
        }

        if (iconObject != null)
            iconObject.SetActive(false);
    }
}
