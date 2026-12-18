using UnityEngine;

// Moves, scales and rotates this object every frame.
public class SunAnimator : MonoBehaviour
{
    [Header("Move (bobbing)")]
    [SerializeField] private float bobHeight = 0.3f;
    [SerializeField] private float bobSpeed = 1f;

    [Header("Scale (pulsing)")]
    [SerializeField] private float pulseAmount = 0.1f;
    [SerializeField] private float pulseSpeed = 1.5f;

    [Header("Rotate (spinning)")]
    [SerializeField] private float spinDegreesPerSecond = 5f;

    private Vector3 startPosition;
    private Vector3 startScale;
    private float timer;

    private void Start()
    {
        // Remember where we started (in local space)
        startPosition = transform.localPosition;
        startScale = transform.localScale;
    }

    private void Update()
    {
        // timer grows by the time of each frame, so it counts seconds
        timer += Time.deltaTime;

        // MOVE: sine goes smoothly between -1 and 1
        float offset = Mathf.Sin(timer * bobSpeed) * bobHeight;
        transform.localPosition = startPosition + Vector3.up * offset;

        // SCALE: pulse stays close to 1 (0.9 to 1.1)
        float pulse = 1f + Mathf.Sin(timer * pulseSpeed) * pulseAmount;
        transform.localScale = startScale * pulse;

        // ROTATE: turn a small angle each frame
        transform.Rotate(Vector3.up, spinDegreesPerSecond * Time.deltaTime, Space.Self);
    }
}