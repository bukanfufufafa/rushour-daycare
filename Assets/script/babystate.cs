using UnityEngine;
using System;
using System.Collections.Generic;

public class BabyStateController : MonoBehaviour
{
    public enum BabyNeed { None, NeedMilk, WantSleep, DirtyDiaper, NeedToy, Pulang }

    [Header("Umum")]
    public BabyNeed currentNeed = BabyNeed.None;
    public int happiness = 0;
    public int pointsPerNeed = 25;
    public Transform holdPoint;

    [Header("Waktu")]
    public float responseTimeLimit = 10f;
    public float minDelayBeforeNeed = 2f;
    public float maxDelayBeforeNeed = 5f;

    [Header("Durasi Per Need")]
    public float milkDuration = 10f;
    public float sleepDuration = 15f;
    public float toyDuration = 8f;

    [Header("Prefab Puddle")]
    public GameObject puddlePrefab;
    public float puddleYPosition = 0.05f;

    [Header("Audio Menangis")]
    public AudioSource audiosource;
    public AudioClip audioclip;
    public bool loopCry = true; // 🔄 Kalau true, audio akan looping selama bayi butuh sesuatu

    private float timer = 0f;
    private bool needActive = false;
    private bool needFulfilled = false;
    public bool actionOngoing = false;

    private GameObject heldMilkObject = null;
    private HashSet<BabyNeed> usedNeeds = new();
    private HashSet<BabyNeed> fulfilledNeeds = new();

    public Action<BabyNeed> OnNeedChanged;
    [SerializeField] private bool isBeingHeld = false;
    void Start()
    {
        Invoke(nameof(SetNextNeedDelayed), UnityEngine.Random.Range(minDelayBeforeNeed, maxDelayBeforeNeed));

        if (audiosource != null)
        {
            audiosource.playOnAwake = false;
            audiosource.loop = loopCry;
        }
    }

    void Update()
    {
        if (currentNeed == BabyNeed.Pulang || currentNeed == BabyNeed.None) return;

        timer -= Time.deltaTime;
        if (timer <= 0f && needActive) FinishNeed();
        if (timer <= 0f && actionOngoing) FinishNeed();
        
    }

    void SetNextNeedDelayed() => Invoke(nameof(SetNextNeed), UnityEngine.Random.Range(minDelayBeforeNeed, maxDelayBeforeNeed));

    void SetNextNeed()
    {
        if (usedNeeds.Count >= 4)
        {
            currentNeed = BabyNeed.Pulang;
            OnNeedChanged?.Invoke(currentNeed);
            return;
        }

        var availableNeeds = new List<BabyNeed>();
        foreach (BabyNeed need in Enum.GetValues(typeof(BabyNeed)))
        {
            if (need == BabyNeed.None || need == BabyNeed.Pulang || usedNeeds.Contains(need)) continue;
            availableNeeds.Add(need);
        }

        if (availableNeeds.Count == 0)
        {
            SetNextNeedDelayed();
            return;
        }

        currentNeed = availableNeeds[UnityEngine.Random.Range(0, availableNeeds.Count)];
        usedNeeds.Add(currentNeed);
        timer = responseTimeLimit;
        needActive = true;
        needFulfilled = false;
        actionOngoing = false;

        // 🔊 Mainkan suara bayi menangis saat mulai butuh sesuatu
        if (audiosource != null && audioclip != null)
        {
            audiosource.clip = audioclip;
            if (loopCry) audiosource.loop = true;
            audiosource.Play();
        }

        OnNeedChanged?.Invoke(currentNeed);
    }

    public void ReceiveMilk(GameObject milkObj)
    {
        if (holdPoint != null && milkObj != null)
        {
            heldMilkObject = milkObj;
            milkObj.transform.SetParent(holdPoint);
            milkObj.transform.localPosition = Vector3.zero;
            milkObj.transform.localRotation = Quaternion.identity;
        }
        FulfillNeed();
    }

    public void FulfillNeed()
    {
        if (!needActive || needFulfilled) return;

        needFulfilled = true;
        needActive = false;
        fulfilledNeeds.Add(currentNeed);

        // 🔇 Hentikan suara menangis
        StopCry();

        if (currentNeed == BabyNeed.DirtyDiaper)
        {
            FinishNeed();
            return;
        }

        timer = GetActionDuration(currentNeed);
        actionOngoing = true;
    }

    float GetActionDuration(BabyNeed need) => need switch
    {
        BabyNeed.NeedMilk => milkDuration,
        BabyNeed.WantSleep => sleepDuration,
        BabyNeed.NeedToy => toyDuration,
        _ => 10f
    };

    void FinishNeed()
    {
        if (!needFulfilled && currentNeed == BabyNeed.DirtyDiaper && puddlePrefab != null)
        {
            Vector3 pos = new(transform.position.x, puddleYPosition, transform.position.z);
            Instantiate(puddlePrefab, pos, Quaternion.Euler(90f, 0f, 0f));
        }

        if (needFulfilled) happiness = Mathf.Min(happiness + pointsPerNeed, 100);
        if (heldMilkObject != null) Destroy(heldMilkObject);

        // 🔇 Hentikan suara menangis
        StopCry();

        currentNeed = BabyNeed.None;
        needActive = false;
        actionOngoing = false;

        OnNeedChanged?.Invoke(currentNeed);
        SetNextNeedDelayed();
    }

    void StopCry()
    {
        if (audiosource != null && audiosource.isPlaying)
        {
            audiosource.Stop();
        }
    }

    public bool HasFulfilled(BabyNeed need) => fulfilledNeeds.Contains(need);
    public int GetHappiness() => happiness;
    public bool IsGoingHome() => currentNeed == BabyNeed.Pulang;

    public Dictionary<BabyNeed, bool> GetFulfilledDictionary()
    {
        Dictionary<BabyNeed, bool> result = new();
        foreach (BabyNeed need in Enum.GetValues(typeof(BabyNeed)))
        {
            if (need == BabyNeed.None || need == BabyNeed.Pulang) continue;
            result[need] = fulfilledNeeds.Contains(need);
        }
        return result;
    }

    public bool IsNeeding(BabyNeed need)
    {
        return currentNeed == need;
    }

    public bool CanBePickedUp()
    {
        if (actionOngoing && (currentNeed == BabyNeed.WantSleep || currentNeed == BabyNeed.NeedToy))
        {
            Debug.Log("Bayi sedang melakukan aktivitas: " + currentNeed);
            return false;
        }
        return true;
    }

    public float GetResponseTimer()
    {
        return timer;
    }

    public bool IsBeingHeld()
    {
        return isBeingHeld;
    }

    public void SetBeingHeld(bool status)
    {
        isBeingHeld = status;
    }

}
