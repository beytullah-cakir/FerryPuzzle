using UnityEngine;
using UnityEngine.SceneManagement;

// Keeps the game portrait on any screen. When the window is wider than MaxAspect (a PC monitor,
// a landscape phone, the CrazyGames desktop iframe) the main camera is narrowed to a centred
// portrait strip and black bars fill the sides. Screen Space - Camera canvases follow the camera,
// so the UI and taps stay inside the strip. Narrower (taller) screens use the whole screen.
public class PortraitView : MonoBehaviour
{
    const float MaxAspect = 9f / 16f; // width / height

    Vector2Int lastSize;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Create()
    {
        // A camera that draws nothing but black, behind every scene camera, for the bars.
        var go = new GameObject("PortraitView");
        DontDestroyOnLoad(go);
        var bars = go.AddComponent<Camera>();
        bars.depth = -100;
        bars.cullingMask = 0;
        bars.clearFlags = CameraClearFlags.SolidColor;
        bars.backgroundColor = Color.black;
        go.AddComponent<PortraitView>();
        SceneManager.sceneLoaded += (_, _) => go.GetComponent<PortraitView>().lastSize = default;
    }

    void LateUpdate()
    {
        var size = new Vector2Int(Screen.width, Screen.height);
        var cam = Camera.main;
        if (cam == null || size == lastSize && cam.rect.width < 1f || size.y == 0) return;
        lastSize = size;

        float width = Mathf.Min(1f, MaxAspect / ((float)size.x / size.y)); // share of the screen width
        cam.rect = new Rect((1f - width) / 2f, 0f, width, 1f);
    }
}
