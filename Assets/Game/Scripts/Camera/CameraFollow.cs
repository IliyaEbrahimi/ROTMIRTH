using UnityEngine;

// Follows the player from a fixed offset and shifts ahead toward the aim direction.
public class CameraFollow : MonoBehaviour
{
    public Transform target;               // Player
    public Player_Controller player;       // used to read the aim joystick

    public Vector3 offset = new Vector3(0f, 2.92f, 3.06f);
    public float smoothTime = 0.12f;       // follow smoothing (0 = none)

    [Header("Look ahead")]
    public float lookAhead = 2f;           // how far the camera shifts toward the aim direction
    public float lookAheadSmoothTime = 0.2f;

    private Vector3 followVelocity;
    private Vector3 lookAheadCurrent;
    private Vector3 lookAheadVelocity;

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 aimOffset = Vector3.zero;
        if (player != null && player._aimJoystick != null)
        {
            // same signs as Player_Controller (the camera is rotated 180 degrees)
            Vector3 aim = new Vector3(-player._aimJoystick.Horizontal, 0f, -player._aimJoystick.Vertical);
            aimOffset = Vector3.ClampMagnitude(aim, 1f) * lookAhead;
        }
        lookAheadCurrent = Vector3.SmoothDamp(lookAheadCurrent, aimOffset, ref lookAheadVelocity, lookAheadSmoothTime);

        Vector3 desired = target.position + offset + lookAheadCurrent;
        transform.position = smoothTime > 0f
            ? Vector3.SmoothDamp(transform.position, desired, ref followVelocity, smoothTime)
            : desired;
    }
}
