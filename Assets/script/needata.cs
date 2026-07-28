using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class BabyResultData
{
    public string babyName;
    public int happiness;
    public Dictionary<BabyStateController.BabyNeed, bool> fulfilledNeeds;

    public BabyResultData(string name, int happy, Dictionary<BabyStateController.BabyNeed, bool> needData)
    {
        babyName = name;
        happiness = happy;
        fulfilledNeeds = needData;
    }
}