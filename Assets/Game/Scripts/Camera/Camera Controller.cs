using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 2.92f, 3.06f);
    public float smoothTime = 0.12f;
    Vector3 velocity;

    private void LateUpdate()
    {
        Vector3 desired = target.position + offset;
        transform.position = smoothTime > 0f 
            ? Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime)
            : desired;
    }

}
