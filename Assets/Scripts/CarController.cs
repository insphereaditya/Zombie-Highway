using UnityEngine;

public class CarController : MonoBehaviour
{
    public float moveSpeed = 30f;
    public float turnSpeed = 500f;
    public float maxSteeringAngle = 30f;
    public float returnToCenterSpeed = 200f;

    private float steeringAngle = 0f;
    private Rigidbody rb;
    private bool isCrashed = false;

    [Header("Crash Settings")]
    public float minimumCrashForce = 10f;  // ✅ Force above which car should stop completely

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (isCrashed) return;

        // Constant forward motion
        Vector3 forwardDir = transform.TransformDirection(Vector3.forward);
        rb.linearVelocity = forwardDir * moveSpeed;

        // Input detection
        float horizontalInput;

#if UNITY_ANDROID || UNITY_IOS
        horizontalInput = Input.acceleration.x * 2f;
#else
        horizontalInput = Input.GetAxis("Horizontal");
#endif

        if (Mathf.Abs(horizontalInput) > 0.01f)
        {
            steeringAngle += horizontalInput * turnSpeed * Time.fixedDeltaTime;
            steeringAngle = Mathf.Clamp(steeringAngle, -maxSteeringAngle, maxSteeringAngle);
        }
        else
        {
            steeringAngle = Mathf.MoveTowards(steeringAngle, 0f, returnToCenterSpeed * Time.fixedDeltaTime);
        }

        Quaternion targetRotation = Quaternion.Euler(0, steeringAngle, 0);
        rb.MoveRotation(Quaternion.Lerp(rb.rotation, targetRotation, 5f * Time.fixedDeltaTime));
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Obstacle")) return;

        float impactForce = collision.relativeVelocity.magnitude;
        Debug.Log("💥 Collision Impact: " + impactForce);

        if (impactForce >= minimumCrashForce)
        {
            // 🚫 Hard hit = Crash
            isCrashed = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.constraints = RigidbodyConstraints.FreezeAll;

            Debug.Log("🚫 CRASHED — Car is now frozen");
        }
        else
        {
            // ⚠️ Soft bump/scrape – No crash
            Debug.Log("⚠️ Scrape or soft edge hit — Keep driving");
            // Optionally: play a scrape sound or spark effect
        }
    }

    public bool IsCrashed()
    {
        return isCrashed;
    }
}
