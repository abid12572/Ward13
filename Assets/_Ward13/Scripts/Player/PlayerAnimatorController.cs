using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    private Animator animator;
    private Vector3 lastPosition;

    void Start()
    {
        animator = GetComponent<Animator>();
        lastPosition = transform.position;
    }

    void LateUpdate()
    {
        if (animator == null)
            return;

        Vector3 movement = transform.position - lastPosition;
        movement.y = 0f;

        float speed = movement.magnitude / Mathf.Max(Time.deltaTime, 0.0001f);

        animator.SetFloat("Speed", speed);

        lastPosition = transform.position;
    }
}