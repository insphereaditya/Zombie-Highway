using UnityEngine;

public class Rotation : MonoBehaviour
{
    public float rotationSpeed = 45f; // Degrees per second

    void Update()
    {
        // Rotate clockwise around the Y-axis
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
    }
}
