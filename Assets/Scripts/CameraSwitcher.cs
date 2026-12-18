using UnityEngine;
using UnityEngine.InputSystem;

// Press C to switch between perspective and orthographic projection.
[RequireComponent(typeof(Camera))]
public class CameraSwitcher : MonoBehaviour
{
    [SerializeField] private float orthographicSize = 15f;

    private Camera cam;

    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.cKey.wasPressedThisFrame)
        {
            cam.orthographic = !cam.orthographic;
            cam.orthographicSize = orthographicSize;
        }
    }
}