using UnityEngine;

public class ChaseCamera : MonoBehaviour
{
    public Transform followTarget;          // Reference to car follow point
    public float smoothSpeed = 5f;
    public Vector3 cameraOffset = new Vector3(0f, 5f, -10f);
    public float postCrashSpeed = 120f;

    private CarController carController;
    private bool hasCrashed = false;

    private Vector3 lockedForward; // Direction to keep moving
    private Quaternion lockedRotation; // Freeze current rotation
    private Vector3 lockedPosition; // Freeze Y height

    void Start()
    {
        if (followTarget != null)
        {
            carController = followTarget.GetComponentInParent<CarController>();
        }
    }

    void LateUpdate()
    {
        if (followTarget == null) return;

        // Check if car just crashed
        if (!hasCrashed && carController != null && carController.IsCrashed())
        {
            hasCrashed = true;

            // Lock current camera values
            lockedForward = transform.forward.normalized;
            lockedRotation = transform.rotation;
            lockedPosition = transform.position;
        }

        if (!hasCrashed)
        {
            // Regular follow
            Vector3 desiredPosition = followTarget.position + cameraOffset;
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
            transform.position = smoothedPosition;

            // Look at car
            transform.LookAt(followTarget.position + new Vector3(0f, 1.5f, 0f));
        }
        else
        {
            // After crash: move forward, stay locked in height and angle
            transform.position += lockedForward * postCrashSpeed * Time.deltaTime;

            // Preserve locked rotation (no new lookAt)
            transform.rotation = lockedRotation;

            // Optionally: lock Y height if sinking
            Vector3 pos = transform.position;
            pos.y = lockedPosition.y;
            transform.position = pos;
        }
    }
}
