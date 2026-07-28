using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BabyDataPanel : MonoBehaviour
{
    public TMP_Text nameText;

    [Header("Ikon Kebutuhan")]
    public Image milkIcon;
    public Image diaperIcon;
    public Image sleepIcon;
    public Image toyIcon;

    [Header("Sprite Milk")]
    public Sprite milkCheck;
    public Sprite milkCross;

    [Header("Sprite Diaper")]
    public Sprite diaperCheck;
    public Sprite diaperCross;

    [Header("Sprite Sleep")]
    public Sprite sleepCheck;
    public Sprite sleepCross;

    [Header("Sprite Toy")]
    public Sprite toyCheck;
    public Sprite toyCross;

    [Header("Happiness Bar")]
    public RectTransform happinessBarRect;     // Drag RectTransform bar container
    public Image happinessBarFill;             // Drag Image isi bar (warna)

    // Konfigurasi posisi & ukuran bar
    private float minX = 18.408f;
    private float maxX = 239f;
    private float minWidth = 37.668f;
    private float maxWidth = 470f;

    public void ShowData(BabyResultData result)
    {
        // Tampilkan nama bayi
        nameText.text = result.babyName;

        // Update ikon kebutuhan
        bool fulfilledMilk = result.fulfilledNeeds.TryGetValue(BabyStateController.BabyNeed.NeedMilk, out bool milk) && milk;
        bool fulfilledDiaper = result.fulfilledNeeds.TryGetValue(BabyStateController.BabyNeed.DirtyDiaper, out bool diaper) && diaper;
        bool fulfilledSleep = result.fulfilledNeeds.TryGetValue(BabyStateController.BabyNeed.WantSleep, out bool sleep) && sleep;
        bool fulfilledToy = result.fulfilledNeeds.TryGetValue(BabyStateController.BabyNeed.NeedToy, out bool toy) && toy;

        milkIcon.sprite = fulfilledMilk ? milkCheck : milkCross;
        diaperIcon.sprite = fulfilledDiaper ? diaperCheck : diaperCross;
        sleepIcon.sprite = fulfilledSleep ? sleepCheck : sleepCross;
        toyIcon.sprite = fulfilledToy ? toyCheck : toyCross;

        // Bar UI berdasarkan happiness (0-100)
        float t = Mathf.Clamp01(result.happiness / 100f);

        if (happinessBarRect != null)
        {
            Vector2 anchoredPos = happinessBarRect.anchoredPosition;
            anchoredPos.x = Mathf.Lerp(minX, maxX, t);
            happinessBarRect.anchoredPosition = anchoredPos;

            Vector2 size = happinessBarRect.sizeDelta;
            size.x = Mathf.Lerp(minWidth, maxWidth, t);
            happinessBarRect.sizeDelta = size;
        }

        // Ganti warna bar
        if (happinessBarFill != null)
        {
            if (result.happiness > 50)
                happinessBarFill.color = Color.green;
            else if (result.happiness >= 30)
                happinessBarFill.color = Color.yellow;
            else
                happinessBarFill.color = Color.red;
        }
    }
}
