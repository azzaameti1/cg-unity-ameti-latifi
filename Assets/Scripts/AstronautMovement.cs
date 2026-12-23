using UnityEngine;
using UnityEngine.InputSystem;

// Walks the astronaut with WASD or the arrow keys (hold Shift to run)
// and tells the Animator how fast she is going.
[RequireComponent(typeof(Animator))]
public class AstronautMovement : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 1.2f;
    [SerializeField] private float runSpeed = 3f;
    [SerializeField] private float turnDegreesPerSecond = 540f;
    [SerializeField] private float areaHalfSize = 2.6f;   // keeps her on the platform

    private Animator animator;
    private Vector3 areaCentre;

    private void Start()
    {
        animator = GetComponent<Animator>();
        areaCentre = transform.position;   // she starts in the middle of the platform
    }

    private void Update()
    {
        // Do nothing while the menu has paused the game
        if (Keyboard.current == null || Time.deltaTime <= 0f) return;

        Keyboard keys = Keyboard.current;
        float x = 0f;
        float z = 0f;
        if (keys.aKey.isPressed || keys.leftArrowKey.isPressed) x -= 1f;
        if (keys.dKey.isPressed || keys.rightArrowKey.isPressed) x += 1f;
        if (keys.sKey.isPressed || keys.downArrowKey.isPressed) z -= 1f;
        if (keys.wKey.isPressed || keys.upArrowKey.isPressed) z += 1f;

        // Move relative to the camera, flattened onto the ground plane
        Transform cam = Camera.main.transform;
        Vector3 forward = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;
        Vector3 direction = Vector3.ClampMagnitude(right * x + forward * z, 1f);

        bool moving = direction.sqrMagnitude > 0.01f;
        bool running = keys.leftShiftKey.isPressed || keys.rightShiftKey.isPressed;

        // Blend tree thresholds: 0 = idle, 0.5 = walk, 1 = run
        float blend = moving ? (running ? 1f : 0.5f) : 0f;
        animator.SetFloat("Speed", blend, 0.15f, Time.deltaTime);   // 0.15 s smoothing

        if (!moving) return;

        // Turn towards the walking direction using quaternions
        Quaternion wanted = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, wanted, turnDegreesPerSecond * Time.deltaTime);

        // Move, then clamp so she cannot leave the platform
        float speed = running ? runSpeed : walkSpeed;
        Vector3 position = transform.position + direction * speed * Time.deltaTime;
        position.x = Mathf.Clamp(position.x, areaCentre.x - areaHalfSize, areaCentre.x + areaHalfSize);
        position.z = Mathf.Clamp(position.z, areaCentre.z - areaHalfSize, areaCentre.z + areaHalfSize);
        transform.position = position;
    }
}