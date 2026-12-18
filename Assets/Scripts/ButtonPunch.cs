using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Shrinks a button briefly when clicked. Added to every scene button automatically.
public class ButtonPunch : MonoBehaviour
{
    const float PressedScale = 0.9f;
    const float Duration = 0.15f;

    Vector3 _baseScale;
    float _time = -1f; // seconds into the punch, or -1 when idle

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Hook() => SceneManager.sceneLoaded += (_, _) =>
    {
        foreach (var button in FindObjectsByType<Button>(FindObjectsInactive.Include))
            if (!button.TryGetComponent<ButtonPunch>(out _))
                button.gameObject.AddComponent<ButtonPunch>();
    };

    void Start()
    {
        GetComponent<Button>().onClick.AddListener(() =>
        {
            if (!isActiveAndEnabled) return;
            if (_time < 0f) _baseScale = transform.localScale; // not mid-punch: this is the resting scale
            _time = 0f;
        });
    }

    // LateUpdate runs after Animators, so a panel animation that keys the scale cannot overwrite the punch.
    void LateUpdate()
    {
        if (_time < 0f) return;
        // Unscaled time: buttons must still animate while the game is paused.
        _time += Time.unscaledDeltaTime;
        if (_time >= Duration) { Rest(); return; }
        var dip = Mathf.Sin(_time / Duration * Mathf.PI);
        transform.localScale = _baseScale * Mathf.Lerp(1f, PressedScale, dip);
    }

    void Rest()
    {
        if (_time < 0f) return;
        transform.localScale = _baseScale;
        _time = -1f;
    }

    void OnDisable() => Rest();
}
