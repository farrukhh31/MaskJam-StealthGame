using UnityEngine;

public class PlayerMovementNew : MonoBehaviour
{
    private Animator animator;

    public float turnSpeed = 120f;
    float verticalInput;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        verticalInput = Input.GetAxisRaw("Vertical");
        float horizontal = Input.GetAxisRaw("Horizontal");

        bool isMoving = Mathf.Abs(verticalInput) > 0.1f;

        bool isSlow = !Input.GetKey(KeyCode.LeftShift); 

        animator.SetBool("Move", isMoving);
        animator.SetBool("IsSlow", isSlow);

        if (Mathf.Abs(horizontal) > 0.1f)
        {
            transform.Rotate(0f, horizontal * turnSpeed * Time.deltaTime, 0f);
        }
    }

    void OnAnimatorMove()
    {
        if (!animator) return;

        Vector3 delta = animator.deltaPosition;

        // movement direction
        float direction = Mathf.Sign(verticalInput);
        transform.position += transform.forward * delta.magnitude * direction;
    }
}