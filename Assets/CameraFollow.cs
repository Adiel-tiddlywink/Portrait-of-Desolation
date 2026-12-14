using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // How far the camera sits from the player.
    // The z of -10 keeps the camera in front of the 2D scene.
    public Vector3 offset = new Vector3(0f, 0f, -10f);

    // How long the camera takes to catch up.
    // A smaller number makes the camera follow faster.
    public float smoothTime = 0.25f;

    // SmoothDamp uses this to remember the camera's speed.
    // You don't need to change it.
    private Vector3 velocity = Vector3.zero;

    // The thing the camera follows.
    // You drag the player into this slot in the Inspector.
    [SerializeField] private Transform target;

    // LateUpdate runs every frame, after all the Update functions.
    // This makes sure the player has already moved.
    void LateUpdate()
    {
        // Work out where the camera should end up.
        Vector3 desiredPosition = target.position + offset;

        // Move the camera a little closer to that spot.
        // It slows down as it gets near, so it feels smooth.
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, smoothTime);
    }
}