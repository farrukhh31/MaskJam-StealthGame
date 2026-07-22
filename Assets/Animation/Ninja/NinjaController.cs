using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMove : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 6f;
    public float crouchSpeed = 3f;
    public float turnSpeed = 120f;

    [Header("Animation Settings")]
    public float animationSmoothTime = 0.1f;

    [Header("References")]
    [SerializeField] private Animator anim;

    private Rigidbody rb;
    private bool isCrouching;
    private float moveInput;
    private float animSpeed; 

    private static readonly int SpeedHash = Animator.StringToHash("speed");
    private static readonly int CrouchHash = Animator.StringToHash("isCrouching");

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        if (anim == null)
            anim = GetComponent<Animator>();
    }

    void Update()
    {
        // --- INPUT ---
        isCrouching = Input.GetKey(KeyCode.LeftControl);

        moveInput = 0f;
        if (Input.GetKey(KeyCode.W)) moveInput = 1f;
        else if (Input.GetKey(KeyCode.S)) moveInput = -1f;

        UpdateAnimations();
    }

    void FixedUpdate()
    {
        HandleRotation();
        HandleMovement();
    }

    // ---------------- MOVEMENT ----------------

    void HandleRotation()
    {
        float turn = 0f;
        if (Input.GetKey(KeyCode.A)) turn = -1f;
        else if (Input.GetKey(KeyCode.D)) turn = 1f;

        if (turn == 0f) return;

        Quaternion rotation = Quaternion.Euler(
            0f,
            turn * turnSpeed * Time.fixedDeltaTime,
            0f
        );

        rb.MoveRotation(rb.rotation * rotation);
    }

    void HandleMovement()
    {
        float speed = isCrouching ? crouchSpeed : moveSpeed;

        Vector3 move =
            transform.forward *
            moveInput *
            speed *
            Time.fixedDeltaTime;

        rb.MovePosition(rb.position + move);
    }

    // ---------------- ANIMATION ----------------

    void UpdateAnimations()
    {
        if (anim == null) return;

        float targetSpeed = Mathf.Abs(moveInput);
        animSpeed = Mathf.Lerp(animSpeed, targetSpeed, animationSmoothTime);

        anim.SetFloat(SpeedHash, animSpeed);
        anim.SetBool(CrouchHash, isCrouching);
    }
}
