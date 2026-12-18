using UnityEngine;
using UnityEngine.InputSystem;

// Moves the camera along a Bezier path at the start of the scene
// and keeps it looking at a target (the Sun).
public class CameraRailFollower : MonoBehaviour
{
    [SerializeField] private BezierPath path;
    [SerializeField] private Transform lookTarget;
    [SerializeField] private float duration = 10f;
    [SerializeField] private AnimationCurve easing = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    [SerializeField] private float turnSpeed = 3f;

    private float timer;
    private bool finished;

    private void Update()
    {
        if (path == null || finished) return;

        // Press Space to skip the intro
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            timer = duration;
        }

        timer += Time.deltaTime;

        // progress goes evenly from 0 to 1; the easing curve reshapes it
        float progress = Mathf.Clamp01(timer / duration);
        float t = easing.Evaluate(progress);

        // Position: a point on the Bezier curve
        transform.position = path.GetPoint(t);

        // Rotation: turn smoothly towards the target
        if (lookTarget != null)
        {
            Vector3 direction = lookTarget.position - transform.position;
            Quaternion wanted = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, wanted, turnSpeed * Time.deltaTime);
        }

        if (progress >= 1f) finished = true;
    }
}