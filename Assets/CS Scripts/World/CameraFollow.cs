using System.Collections;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public static CameraFollow Instance;

    [Header("Follow Settings")]
    public Vector3 offset = new Vector3(0f, 0f, -10f);
    public float smoothTime = 0.25f;

    [Header("Optional Room Boundaries")]
    public bool clampToRoomBounds = false;
    public Vector2 minBounds = new Vector2(-20f, -5f);
    public Vector2 maxBounds = new Vector2(20f, 10f);

    [SerializeField] private Transform target;

    private Vector3 basePosition;
    private Vector3 velocity = Vector3.zero;
    private Vector3 shakeOffset = Vector3.zero;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        SnapToTarget();
    }

    // Instantly moves the camera to the player without smoothing (used during room transitions)
    public void SnapToTarget()
    {
        if (target == null) return;

        velocity = Vector3.zero;
        basePosition = GetTargetPosition();
        transform.position = basePosition + shakeOffset;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = GetTargetPosition();

        // Uses unscaledDeltaTime so camera smoothing doesn't freeze during hitstop
        basePosition = Vector3.SmoothDamp(
            basePosition,
            desiredPosition,
            ref velocity,
            smoothTime,
            Mathf.Infinity,
            Time.unscaledDeltaTime
        );

        transform.position = basePosition + shakeOffset;
    }

    // Gets the target position with offset and optional room clamping applied
    private Vector3 GetTargetPosition()
    {
        Vector3 desiredPosition = target.position + offset;

        if (clampToRoomBounds)
        {
            desiredPosition.x = Mathf.Clamp(desiredPosition.x, minBounds.x, maxBounds.x);
            desiredPosition.y = Mathf.Clamp(desiredPosition.y, minBounds.y, maxBounds.y);
        }

        return desiredPosition;
    }

    public void Shake(float duration = 0.15f, float magnitude = 0.35f)
    {
        StopAllCoroutines();
        StartCoroutine(ShakeRoutine(duration, magnitude));
    }

    private IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;
            shakeOffset = new Vector3(x, y, 0f);

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        shakeOffset = Vector3.zero;
    }
}
