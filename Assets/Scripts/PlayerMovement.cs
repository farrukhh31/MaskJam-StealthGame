using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        bool isMoving = Mathf.Abs(h) > 0.1f || Mathf.Abs(v) > 0.1f;
        bool slowMode = Input.GetKey(KeyCode.Space);

        animator.SetBool("Move", isMoving);
        animator.SetBool("IsSlow", slowMode);

        // Rotate character (root motion does forward movement)
        if (isMoving)
        {
            Vector3 direction = new Vector3(h, 0f, v);
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                lookRotation,
                10f * Time.deltaTime
            );
        }
    }
}
