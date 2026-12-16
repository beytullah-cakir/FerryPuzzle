using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Shrinks a button briefly when clicked. Added to every scene button automatically.
public class ButtonPunch : MonoBehaviour
{
    const float PressedScale = 0.9f;
    const float Duration = 0.15f;

    Vector3 _baseScale;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Hook() => SceneManager.sceneLoaded += (_, _) =>
    {
        foreach (var button in FindObjectsByType<Button>(FindObjectsInactive.Include))
            if (!button.TryGetComponent<ButtonPunch>(out _))
                button.gameObject.AddComponent<ButtonPunch>();
    };

    void Start()
    {
        _baseScale = transform.localScale;
        GetComponent<Button>().onClick.AddListener(() =>
        {
            if (!isActiveAndEnabled) return;
            StopAllCoroutines();
            StartCoroutine(Punch());
        });
    }

    IEnumerator Punch()
    {
        // Unscaled time: buttons must still animate while the game is paused.
        for (float t = 0; t < Duration; t += Time.unscaledDeltaTime)
        {
            var dip = Mathf.Sin(t / Duration * Mathf.PI);
            transform.localScale = _baseScale * Mathf.Lerp(1f, PressedScale, dip);
            yield return null;
        }
        transform.localScale = _baseScale;
    }

    void OnDisable()
    {
        if (_baseScale != Vector3.zero) transform.localScale = _baseScale;
    }
}
