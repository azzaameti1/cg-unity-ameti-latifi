using UnityEngine;
using UnityEngine.InputSystem;

// Click a body to read about it. Uses Physics.Raycast from the camera.
[RequireComponent(typeof(Camera))]
public class PlanetSelector : MonoBehaviour
{
    private Camera cam;
    private string title = "";
    private string info = "";

    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    private void Update()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame) return;

        // A ray that starts at the camera and goes through the mouse position
        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());

        // hit tells us which collider the ray touched first
        if (Physics.Raycast(ray, out RaycastHit hit, 500f))
        {
            ShowInfo(hit.collider.name);
        }
        else
        {
            title = "";   // clicked empty space: close the panel
        }
    }

    private void ShowInfo(string objectName)
    {
        switch (objectName)
        {
            case "Sun":
                title = "The Sun";
                info = "The star at the centre of our system. It is about 109 times wider than Earth, and its surface is about 5,500 °C.";
                break;
            case "EarthModel":
                title = "Earth";
                info = "The third planet from the Sun. One orbit takes about 365 days, and water covers about 71% of its surface.";
                break;
            case "MoonModel":
                title = "The Moon";
                info = "Earth's only natural satellite, about 384,400 km away. It circles Earth in about 27 days.";
                break;
            default:
                title = "Asteroid";
                info = "A small rocky body. This one is built from code and moves with Unity physics.";
                break;
        }
    }

    // Draws the information panel on top of the scene
    private void OnGUI()
    {
        if (title == "") return;

        // Scale the panel with the window height so it stays readable
        float scale = Screen.height / 720f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

        GUIStyle titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 26, fontStyle = FontStyle.Bold };
        GUIStyle textStyle = new GUIStyle(GUI.skin.label) { fontSize = 18, wordWrap = true };

        GUI.Box(new Rect(20, 20, 360, 180), "");
        GUI.Label(new Rect(36, 30, 330, 36), title, titleStyle);
        GUI.Label(new Rect(36, 74, 330, 116), info, textStyle);
    }
}
