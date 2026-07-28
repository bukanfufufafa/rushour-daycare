using UnityEngine;

[RequireComponent(typeof(Animator))]
public class BabyAnimatorController : MonoBehaviour
{
    public Animator animator;
    public BabyStateController babyState;

    private string currentTrigger = ""; // menyimpan animasi terakhir

    private void Awake()
    {
        animator = GetComponent<Animator>();
        babyState = GetComponent<BabyStateController>();

        if (babyState != null)
        {
            babyState.OnNeedChanged += OnNeedChanged;
        }
    }

    private void OnDestroy()
    {
        if (babyState != null)
        {
            babyState.OnNeedChanged -= OnNeedChanged;
        }
    }

    private void Update()
    {
        if (babyState == null || babyState.IsGoingHome())
        {
            PlayOnly("Idle");
            return;
        }

        if (babyState.actionOngoing)
        {
            switch (babyState.currentNeed)
            {
                case BabyStateController.BabyNeed.WantSleep:
                    PlayOnly("Sleep");
                    break;
                case BabyStateController.BabyNeed.NeedToy:
                    PlayOnly("Play");
                    break;
                case BabyStateController.BabyNeed.NeedMilk:
                    PlayOnly("Milk");
                    break;
            }
        }
        else if (babyState.currentNeed != BabyStateController.BabyNeed.None)
        {
            PlayOnly("Crying");
        }
        else
        {
            PlayOnly("Idle");
        }
    }

    private void OnNeedChanged(BabyStateController.BabyNeed newNeed)
    {
        if (newNeed == BabyStateController.BabyNeed.Pulang)
        {
            PlayOnly("Idle");
        }
        else if (newNeed != BabyStateController.BabyNeed.None)
        {
            PlayOnly("Crying");
        }
    }

    private void PlayOnly(string trigger)
    {
        if (trigger == currentTrigger) return;

        ResetAllTriggers();
        animator.SetTrigger(trigger);
        currentTrigger = trigger;
    }

    private void ResetAllTriggers()
    {
        animator.ResetTrigger("Idle");
        animator.ResetTrigger("Crying");
        animator.ResetTrigger("Sleep");
        animator.ResetTrigger("Play");
        animator.ResetTrigger("Milk");
    }
}
