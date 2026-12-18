using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Iris wipe between scenes: black closes in to the centre, the scene loads, then it opens again.
// Usage: SceneTransition.Load(1) with a build index from Build Profiles > Scene List.
// Creates itself on first use and survives scene loads.
public class SceneTransition : MonoBehaviour
{
    const float Duration = 0.5f; // seconds per half (close or open)

    static SceneTransition instance;
    static readonly int RadiusId = Shader.PropertyToID("_Radius");
    static readonly int AspectId = Shader.PropertyToID("_Aspect");

    Image overlay;
    Material material;
    bool busy;

    const int LevelsPerAd = 3; // a midgame ad on every 3rd Next Level / Try Again
    static int levelTransitions; // resets each time the game starts

    public static void Load(int buildIndex)
    {
        if (instance == null) instance = Create();
        if (!instance.busy) instance.StartCoroutine(instance.Run(buildIndex));
    }

    // For UI Button OnClick in the Inspector (it cannot call static methods).
    public void LoadScene(int buildIndex) => Load(buildIndex);

    static SceneTransition Create()
    {
        var go = new GameObject("SceneTransition");
        DontDestroyOnLoad(go);

        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = short.MaxValue; // above every other UI
        go.AddComponent<GraphicRaycaster>();

        var t = go.AddComponent<SceneTransition>();
        var imageGo = new GameObject("Overlay", typeof(RectTransform));
        imageGo.transform.SetParent(go.transform, false);
        var rect = (RectTransform)imageGo.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;

        t.material = new Material(Shader.Find("FerryPuzzle/CircleWipe"));
        t.overlay = imageGo.AddComponent<Image>();
        t.overlay.material = t.material;
        t.overlay.raycastTarget = true; // swallow taps while the wipe runs
        t.overlay.enabled = false;
        return t;
    }

    IEnumerator Run(int buildIndex)
    {
        busy = true;
        overlay.enabled = true; // also blocks taps while an ad plays

        // Reloading the level scene means Next Level or Try Again: the one place a midgame ad fits.
        // Menu navigation never shows one (CrazyGames rule).
        if (buildIndex == SceneManager.GetActiveScene().buildIndex && ++levelTransitions % LevelsPerAd == 0)
        {
            bool adDone = false;
            CrazyGamesBridge.Midgame(() => adDone = true);
            yield return new WaitUntil(() => adDone);
        }

        yield return Animate(1f, 0f);
        yield return SceneManager.LoadSceneAsync(buildIndex);
        yield return Animate(0f, 1f);

        overlay.enabled = false;
        busy = false;
    }

    // t = 1: circle covers the whole screen (corners included); t = 0: fully black.
    IEnumerator Animate(float from, float to)
    {
        for (float time = 0f; time < Duration; time += Time.unscaledDeltaTime)
        {
            SetOpen(Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, time / Duration)));
            yield return null;
        }
        SetOpen(to);
    }

    void SetOpen(float t)
    {
        float aspect = (float)Screen.width / Screen.height;
        float maxRadius = Mathf.Sqrt(aspect * aspect + 1f) * 0.5f; // centre to corner
        material.SetFloat(AspectId, aspect);
        material.SetFloat(RadiusId, t * maxRadius);
    }
}
