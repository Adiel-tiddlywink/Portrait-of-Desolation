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
        basePosition = transform.position;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;

        if (clampToRoomBounds)
        {
            desiredPosition.x = Mathf.Clamp(desiredPosition.x, minBounds.x, maxBounds.x);
            desiredPosition.y = Mathf.Clamp(desiredPosition.y, minBounds.y, maxBounds.y);
        }

        // Pass Mathf.Infinity and Time.unscaledDeltaTime so SmoothDamp never freezes during Hitstop!
        basePosition = Vector3.SmoothDamp(basePosition, desiredPosition, ref velocity, smoothTime, Mathf.Infinity, Time.unscaledDeltaTime);
        transform.position = basePosition + shakeOffset;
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
