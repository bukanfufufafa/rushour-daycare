using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PlayerSlipController : MonoBehaviour
{
    public float slipForce = 5f;
    public float fallbackSlipDuration = 1f;

    private bool isSlipping = false;
    private float slipTimer = 0f;
    private Vector3 slipDirection;

    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (!isSlipping) return;

        slipTimer -= Time.deltaTime;

        if (slipTimer > 0f)
        {
            transform.position += slipDirection * slipForce * Time.deltaTime;
        }
        else
        {
            isSlipping = false;
            animator.ResetTrigger("Slip");
        }
    }

    public void TriggerSlip()
    {
        if (isSlipping) return;

        isSlipping = true;
        slipDirection = transform.forward;

        animator.SetTrigger("Slip");

        // Dapatkan durasi animasi slip
        slipTimer = GetAnimationClipLength("Slip");
        if (slipTimer <= 0f)
            slipTimer = fallbackSlipDuration;
    }

    private float GetAnimationClipLength(string clipName)
    {
        if (animator.runtimeAnimatorController == null)
            return 0f;

        foreach (var clip in animator.runtimeAnimatorController.animationClips)
        {
            if (clip.name == clipName)
                return clip.length;
        }

        return 0f;
    }

    public bool IsSlipping()
    {
        return isSlipping;
    }
}
