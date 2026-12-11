
using UnityEngine;

public class Player_Controller : MonoBehaviour
{
    [SerializeField] public float Speed = 10f;
    [SerializeField] public Rigidbody rb;
    [SerializeField] public FloatingJoystick _joystick;
    [SerializeField] public FixedJoystick _aimJoystick;
    [SerializeField] public Animator animator;

    public float rotationSpeed = 10f;

    public Gun_Manager gunManager;

    private void FixedUpdate()
    {
        // float horizontal = -_joystick.Horizontal;
        // float vertical = -_joystick.Vertical;
        // //----------------------------------
        // float Aim_horizontal = -_aimJoystick.Horizontal;
        // float Aim_vertical = -_aimJoystick.Vertical;

        
        Vector3 movement = new Vector3(-_joystick.Horizontal, 0f, -_joystick.Vertical);
        Vector3 aim = new Vector3(-_aimJoystick.Horizontal, 0f, -_aimJoystick.Vertical);

        //Move player
        rb.linearVelocity = new Vector3(
            movement.x * Speed,
            rb.linearVelocity.y,
            movement.z * Speed
        );
        
        bool isMoving = movement.sqrMagnitude > 0.01f;
        bool isAiming = aim.sqrMagnitude > 0.01f;

        Vector3 lookDir = isAiming ? aim : (isMoving ? movement : Vector3.zero);
        if (lookDir.sqrMagnitude > 0.01f)
        {
            rb.MoveRotation(
                Quaternion.Slerp(
                    rb.rotation,
                    Quaternion.LookRotation(lookDir),
                    rotationSpeed * Time.fixedDeltaTime
                )
            );
        }

        Vector3 local = transform.InverseTransformDirection(movement.normalized);
            animator.SetInteger("Move", isMoving ? 1 : 0);
            animator.SetFloat("MoveX", isMoving ? local.x : 0f, 0.1f, Time.fixedDeltaTime);
            animator.SetFloat("MoveY", isMoving ? local.z : 1f, 0.1f, Time.fixedDeltaTime);

        bool reloading = gunManager != null && gunManager.IsReloading;
        if (lookDir.magnitude > 0.9f && !reloading)
        {
            animator.SetBool("Shooting", isAiming);
        }
        else
        {
            animator.SetBool("Shooting", false);
        }

    }
}
