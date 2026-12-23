using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Start / pause menu with controls, restart and quit. Input comes from the Input System.
public class MainMenu : MonoBehaviour
{
    // static: keeps its value when the scene is reloaded by Restart
    private static bool skipMenu;

    private bool isOpen;
    private bool hasStarted;

    private void Start()
    {
        hasStarted = skipMenu;
        SetMenu(!skipMenu);
        skipMenu = false;
    }

    private void Update()
    {
        Keyboard keys = Keyboard.current;
        if (keys != null)
        {
            if (!isOpen && (keys.mKey.wasPressedThisFrame || keys.escapeKey.wasPressedThisFrame))
            {
                SetMenu(true);
                return;
            }
            if (isOpen && (keys.enterKey.wasPressedThisFrame || keys.mKey.wasPressedThisFrame))
            {
                Play();
                return;
            }
        }

        if (!isOpen || Mouse.current == null || !Mouse.current.leftButton.wasReleasedThisFrame) return;

        // Mouse y starts at the bottom, GUI y starts at the top
        Vector2 mouse = Mouse.current.position.ReadValue();
        Vector2 point = new Vector2(mouse.x, Screen.height - mouse.y) / Scale();

        if (PlayButton().Contains(point)) Play();
        else if (RestartButton().Contains(point)) Restart();
        else if (CanQuit() && QuitButton().Contains(point)) Quit();
    }

    private void Play()
    {
        hasStarted = true;
        SetMenu(false);
    }

    private void Restart()
    {
        skipMenu = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void Quit()
    {
        Application.Quit();   // only works in the desktop build
    }

    private static bool CanQuit()
    {
        return Application.platform != RuntimePlatform.WebGLPlayer;
    }

    private void SetMenu(bool open)
    {
        isOpen = open;
        Time.timeScale = open ? 0f : 1f;   // 0 pauses movement and physics

        // Switch off scene controls while the menu is open
        SetEnabled(GetComponent<PlanetSelector>(), !open);
        SetEnabled(GetComponent<CameraSwitcher>(), !open);
        SetEnabled(GetComponent<CameraRailFollower>(), !open);
    }

    private static void SetEnabled(MonoBehaviour script, bool value)
    {
        if (script != null) script.enabled = value;
    }

    // The layout is designed for a 720 pixel high window and then scaled
    private static float Scale()
    {
        return Screen.height / 720f;
    }

    private static float CenterX()
    {
        return Screen.width / Scale() / 2f;
    }

    private static Rect PlayButton() { return new Rect(CenterX() - 120, 420, 240, 46); }
    private static Rect RestartButton() { return new Rect(CenterX() - 120, 478, 240, 46); }
    private static Rect QuitButton() { return new Rect(CenterX() - 120, 536, 240, 46); }

    private void OnGUI()
    {
        if (!isOpen) return;

        GUI.matrix = Matrix4x4.Scale(new Vector3(Scale(), Scale(), 1f));

        GUIStyle title = new GUIStyle(GUI.skin.label) { fontSize = 34, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        GUIStyle text = new GUIStyle(GUI.skin.label) { fontSize = 20, alignment = TextAnchor.UpperCenter };
        GUIStyle button = new GUIStyle(GUI.skin.box) { fontSize = 22, alignment = TextAnchor.MiddleCenter };

        float x = CenterX() - 260;
        GUI.Box(new Rect(x, 110, 520, 500), "");
        GUI.Box(new Rect(x, 110, 520, 500), "");   // drawn twice to look darker
        GUI.Label(new Rect(x, 135, 520, 50), "Solar System Explorer", title);
        GUI.Label(new Rect(x, 205, 520, 200),
            "Controls\n\nLeft click: information about an object\nC: perspective / orthographic\nSpace: skip the intro flight\nWASD / arrows: walk (hold Shift to run)\nM or Esc: open this menu", text);

        GUI.Box(PlayButton(), hasStarted ? "Resume" : "Start", button);
        GUI.Box(RestartButton(), "Restart", button);
        if (CanQuit()) GUI.Box(QuitButton(), "Quit", button);
    }
}