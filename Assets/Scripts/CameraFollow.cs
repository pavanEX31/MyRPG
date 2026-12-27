
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;

    [Header("Camera Settings")]
    public float distance = 6f;
    public float height = 1.5f;
    public float mouseSensitivity = 3f;
    public float smoothSpeed = 10f;

    [Header("Camera Collision")]
    public float collisionRadius = 0.25f;
    public float collisionPadding = 0.15f;
    public LayerMask collisionLayers = ~0;

    private float yaw;
    private float pitch = 15f;

    void Start()
    {
        if (target != null)
        {
            yaw = target.eulerAngles.y;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        if (target == null)
            return;

        // Mouse rotation
        yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;

        pitch = Mathf.Clamp(pitch, -20f, 60f);

        // Calculate camera position
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);

        Vector3 targetPosition =
            target.position + Vector3.up * height;

        Vector3 direction = rotation * Vector3.back;

        Vector3 desiredPosition =
            targetPosition + direction * distance;

        // Detect walls and obstacles
        float adjustedDistance = distance;

        RaycastHit[] hits = Physics.SphereCastAll(
            targetPosition,
            collisionRadius,
            direction,
            distance,
            collisionLayers,
            QueryTriggerInteraction.Ignore
        );

        foreach (RaycastHit hit in hits)
        {
            // Ignore the player and its child objects
            if (hit.transform == target ||
                hit.transform.IsChildOf(target))
            {
                continue;
            }

            adjustedDistance = Mathf.Min(
                adjustedDistance,
                Mathf.Max(0.1f, hit.distance - collisionPadding)
            );
        }

        // Move camera closer when blocked
        Vector3 finalPosition =
            targetPosition + direction * adjustedDistance;

        transform.position = Vector3.Lerp(
            transform.position,
            finalPosition,
            smoothSpeed * Time.deltaTime
        );

        transform.LookAt(targetPosition);
    }

    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
