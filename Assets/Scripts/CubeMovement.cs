using UnityEngine;

public class SphereMover : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float minimumCrashForce = 8f; // Adjust as per your needs

    private Rigidbody rb;
    private bool isCrashed = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (isCrashed) return;

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(horizontal, 0f, vertical) * moveSpeed;
        rb.linearVelocity = movement;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Obstacle")) return;

        float impactForce = collision.relativeVelocity.magnitude;
        Debug.Log("💥 Collision Impact: " + impactForce);

        if (impactForce >= minimumCrashForce)
        {
            isCrashed = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.constraints = RigidbodyConstraints.FreezeAll;

            Debug.Log("🚫 CRASHED — Sphere is now frozen");
        }
        else
        {
            Debug.Log("⚠️ Soft hit — Keep rolling");
        }
    }

    public bool IsCrashed()
    {
        return isCrashed;
    }
}
