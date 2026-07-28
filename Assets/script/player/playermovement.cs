using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PlayerSnapRotation8WayAnimator : MonoBehaviour
{
    public enum PlayerID { Player1, Player2 }
    public PlayerID playerID = PlayerID.Player1;

    public float moveSpeed = 5f;
    public Transform holdPoint;
    public Animator animator;

    private Vector3 moveDirection = Vector3.zero;
    private PlayerItemCollector itemCollector;
    private PlayerSlipController slipController;

    private void Start()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        itemCollector = GetComponent<PlayerItemCollector>();
        slipController = GetComponent<PlayerSlipController>();
    }

    void Update()
    {
        // 🚫 Jika tergelincir, abaikan input
        if (slipController != null && slipController.IsSlipping())
        {
            animator.SetBool("isMoving", false);
            return;
        }

        moveDirection = Vector3.zero;
        float angle = float.NaN;

        // 🔹 Ambil input sesuai PlayerID
        bool up = (playerID == PlayerID.Player1) ? Input.GetKey(KeyCode.W) : Input.GetKey(KeyCode.UpArrow);
        bool down = (playerID == PlayerID.Player1) ? Input.GetKey(KeyCode.S) : Input.GetKey(KeyCode.DownArrow);
        bool left = (playerID == PlayerID.Player1) ? Input.GetKey(KeyCode.A) : Input.GetKey(KeyCode.LeftArrow);
        bool right = (playerID == PlayerID.Player1) ? Input.GetKey(KeyCode.D) : Input.GetKey(KeyCode.RightArrow);

        // 🔹 8 arah gerakan
        if (up && left) { angle = 315f; moveDirection = (Vector3.forward + Vector3.left).normalized; }
        else if (up && right) { angle = 45f; moveDirection = (Vector3.forward + Vector3.right).normalized; }
        else if (down && left) { angle = 225f; moveDirection = (Vector3.back + Vector3.left).normalized; }
        else if (down && right) { angle = 135f; moveDirection = (Vector3.back + Vector3.right).normalized; }
        else if (up) { angle = 0f; moveDirection = Vector3.forward; }
        else if (down) { angle = 180f; moveDirection = Vector3.back; }
        else if (left) { angle = 270f; moveDirection = Vector3.left; }
        else if (right) { angle = 90f; moveDirection = Vector3.right; }

        // 🔹 Rotasi + gerak
        if (!float.IsNaN(angle))
        {
            transform.eulerAngles = new Vector3(0, angle, 0);
            transform.position += moveDirection * moveSpeed * Time.deltaTime;
        }

        // 🔹 Update Animator
        bool isMoving = moveDirection != Vector3.zero;
        bool isCarrying = itemCollector != null && itemCollector.IsHolding;

        animator.SetBool("isMoving", isMoving);
        animator.SetBool("isCarrying", isCarrying);
    }
}
