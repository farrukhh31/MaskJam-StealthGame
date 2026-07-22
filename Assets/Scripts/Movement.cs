using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Movement : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float crouchSpeed = 3f;
    public float turnSpeed = 120f;
    public Animator anim;

    private Rigidbody rb;
    private bool isCrouching;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        if (anim == null) anim = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        isCrouching = Input.GetKey(KeyCode.LeftControl);
    }

    void FixedUpdate()
    {
        float turn = 0f;
        if (Input.GetKey(KeyCode.A)) turn = -1f;
        else if (Input.GetKey(KeyCode.D)) turn = 1f;

        Quaternion rotation = Quaternion.Euler(0f, turn * turnSpeed * Time.fixedDeltaTime, 0f);
        rb.MoveRotation(rb.rotation * rotation);

        float moveInput = 0f;
        if (Input.GetKey(KeyCode.W)) moveInput = 1f;
        else if (Input.GetKey(KeyCode.S)) moveInput = -1f;

        float currentMaxSpeed = isCrouching ? crouchSpeed : moveSpeed;
        Vector3 move = transform.forward * moveInput * currentMaxSpeed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + move);

        if (anim != null)
        {
            anim.SetFloat("speed", Mathf.Abs(moveInput));
            anim.SetBool("isCrouching", isCrouching);
        }
    }
}