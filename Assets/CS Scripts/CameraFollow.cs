using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // How far the camera sits from the player. Positions are (x, y, z),
    // so adding them just adds each part. The z of -10 keeps the camera
    // in front of the 2D scene.
    public Vector3 offset = new Vector3(0f, 0f, -10f);

    // Roughly how many seconds the camera takes to catch up.
    // Smaller means a tighter follow.
    private float smoothTime = 0.25f;

    // SmoothDamp remembers the camera's current speed here.
    private Vector3 velocity = Vector3.zero;

    // The thing to follow. Drag the player in here.
    [SerializeField] private Transform target;

    void LateUpdate()
    {
        // Where the camera wants to be: the player's position plus the offset.
        // Example: player at (5, 2, 0) + offset (0, 0, -10) = (5, 2, -10).
        Vector3 desiredPosition = target.position + offset;

        // SmoothDamp moves the camera toward the goal.
        // It starts fast when far away and slows down as it gets close,
        // which makes the motion look smooth instead of jerky.
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, smoothTime);
    }
}