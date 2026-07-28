using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Linq;

public class FulfillmentSummaryDisplay : MonoBehaviour
{
    [Header("Referensi Game Over Controller")]
    public GameOverController gameOverController;

    [Header("Teks UI")]
    public TMP_Text milkQuantityText;
    public TMP_Text milkIncomeText;

    public TMP_Text diaperQuantityText;
    public TMP_Text diaperIncomeText;

    public TMP_Text toyQuantityText;
    public TMP_Text toyIncomeText;

    public TMP_Text sleepQuantityText;
    public TMP_Text sleepIncomeText;

    public TMP_Text totalIncomeText;

    [Header("Harga per Kebutuhan")]
    public int milkPrice = 25;
    public int diaperPrice = 30;
    public int toyPrice = 20;
    public int sleepPrice = 40;

    public void ShowSummary()
    {
        if (gameOverController == null) return;

        List<BabyResultData> results = gameOverController.GetResults();

        int milkCount = 0, diaperCount = 0, toyCount = 0, sleepCount = 0;

        foreach (var result in results)
        {
            if (result.fulfilledNeeds.TryGetValue(BabyStateController.BabyNeed.NeedMilk, out bool milk) && milk)
                milkCount++;

            if (result.fulfilledNeeds.TryGetValue(BabyStateController.BabyNeed.DirtyDiaper, out bool diaper) && diaper)
                diaperCount++;

            if (result.fulfilledNeeds.TryGetValue(BabyStateController.BabyNeed.NeedToy, out bool toy) && toy)
                toyCount++;

            if (result.fulfilledNeeds.TryGetValue(BabyStateController.BabyNeed.WantSleep, out bool sleep) && sleep)
                sleepCount++;
        }

        int milkIncome = milkCount * milkPrice;
        int diaperIncome = diaperCount * diaperPrice;
        int toyIncome = toyCount * toyPrice;
        int sleepIncome = sleepCount * sleepPrice;

        int totalIncome = milkIncome + diaperIncome + toyIncome + sleepIncome;

        // Set teks ke UI
        if (milkQuantityText) milkQuantityText.text = milkCount.ToString();
        if (milkIncomeText) milkIncomeText.text = "$" + milkIncome.ToString();

        if (diaperQuantityText) diaperQuantityText.text = diaperCount.ToString();
        if (diaperIncomeText) diaperIncomeText.text = "$" + diaperIncome.ToString();

        if (toyQuantityText) toyQuantityText.text = toyCount.ToString();
        if (toyIncomeText) toyIncomeText.text = "$" + toyIncome.ToString();

        if (sleepQuantityText) sleepQuantityText.text = sleepCount.ToString();
        if (sleepIncomeText) sleepIncomeText.text = "$" + sleepIncome.ToString();

        if (totalIncomeText) totalIncomeText.text = "$" + totalIncome.ToString();
    }
}
