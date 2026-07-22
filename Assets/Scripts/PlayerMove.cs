using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class RioMovement : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float turnSpeed = 120f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Prevent physics from rotating the player
        rb.freezeRotation = true;
    }

    void FixedUpdate()
    {
        // ----- ROTATION (A / D only) -----
        float turn = 0f;

        if (Input.GetKey(KeyCode.A))
            turn = -1f;
        else if (Input.GetKey(KeyCode.D))
            turn = 1f;

        Quaternion rotation = Quaternion.Euler(0f, turn * turnSpeed * Time.fixedDeltaTime, 0f);
        rb.MoveRotation(rb.rotation * rotation);

        // ----- MOVEMENT (W / S only) -----
        float moveInput = 0f;

        if (Input.GetKey(KeyCode.W))
            moveInput = 1f;
        else if (Input.GetKey(KeyCode.S))
            moveInput = -1f;

        Vector3 move = transform.forward * moveInput * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + move);
    }
}
