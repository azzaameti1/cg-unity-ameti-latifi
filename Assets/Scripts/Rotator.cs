using UnityEngine;

// Rotates this object around its local Y axis using quaternions.
public class Rotator : MonoBehaviour
{
    [SerializeField] private float degreesPerSecond = 30f;

    private void Update()
    {
        // The small rotation needed for this frame only
        Quaternion step = Quaternion.AngleAxis(degreesPerSecond * Time.deltaTime, Vector3.up);

        // Combine it with the current rotation
        transform.localRotation = transform.localRotation * step;
    }
}
