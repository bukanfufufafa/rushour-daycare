using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BabyNeedUI : MonoBehaviour
{
    public Image needIcon;
    public TextMeshProUGUI timerText; // TMP untuk waktu mundur
    public Vector3 offset = new Vector3(0, 2.5f, 0);

    [Header("Ikon kebutuhan bayi")]
    public Sprite iconMilk;
    public Sprite iconSleep;
    public Sprite iconDiaper;
    public Sprite iconToy;
    public Sprite iconHome;
    public Sprite iconNone;

    private Transform targetBaby;
    private BabyStateController babyState;
    private BabyStateController.BabyNeed currentNeed;

    void Start()
    {
        targetBaby = transform.parent;
        if (targetBaby != null)
        {
            babyState = targetBaby.GetComponent<BabyStateController>();
            if (babyState != null)
            {
                babyState.OnNeedChanged += UpdateNeedIcon;
                UpdateNeedIcon(babyState.currentNeed);
            }
        }

        if (timerText != null)
            timerText.enabled = false;
    }

    void Update()
    {
        if (targetBaby != null)
        {
            transform.position = targetBaby.position + offset;
            transform.forward = Camera.main.transform.forward;

            if (babyState != null)
            {
                bool showUI = !babyState.actionOngoing && babyState.currentNeed != BabyStateController.BabyNeed.None;
                needIcon.enabled = showUI;
                if (timerText != null)
                {
                    timerText.enabled = showUI;

                    // Update waktu mundur jika aktif
                    if (showUI)
                    {
                        float timeRemaining = Mathf.Max(0f, babyState.GetResponseTimer());
                        timerText.text = Mathf.CeilToInt(timeRemaining).ToString();
                    }
                }
            }
        }


    }

    void UpdateNeedIcon(BabyStateController.BabyNeed need)
    {
        currentNeed = need;

        switch (need)
        {
            case BabyStateController.BabyNeed.NeedMilk:
                needIcon.sprite = iconMilk;
                break;
            case BabyStateController.BabyNeed.WantSleep:
                needIcon.sprite = iconSleep;
                break;
            case BabyStateController.BabyNeed.DirtyDiaper:
                needIcon.sprite = iconDiaper;
                break;
            case BabyStateController.BabyNeed.NeedToy:
                needIcon.sprite = iconToy;
                break;
            case BabyStateController.BabyNeed.Pulang:
                needIcon.sprite = iconHome;
                timerText.gameObject.SetActive(false);
                break;
            case BabyStateController.BabyNeed.None:
            default:
                needIcon.sprite = iconNone;
                break;
        }

        if (babyState != null)
        {
            bool show = !babyState.actionOngoing && need != BabyStateController.BabyNeed.None;
            needIcon.enabled = show;
            if (timerText != null)
                timerText.enabled = show;
        }
    }

    private void OnDestroy()
    {
        if (babyState != null)
            babyState.OnNeedChanged -= UpdateNeedIcon;
    }
}