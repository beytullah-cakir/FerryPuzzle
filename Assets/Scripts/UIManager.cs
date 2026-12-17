using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public List<GameObject> hearts = new();

    public static UIManager Instance;

    public GameObject vignette;

    [Header("Tutorial pointer")]
    public RectTransform pointer;      // the hand on the Canvas; starts hidden; PowerUps hides it

    public TextMeshProUGUI victoryPanel, gamePanel,mainMenuPrev,mainMenuCur,mainMenuNex;

    

    void Awake()
    {
        Instance = this; // GameManager.Start may call PointAt before this Start runs
        // Hidden until a tutorial asks for it, whatever state it was saved in.
        if (pointer != null) pointer.gameObject.SetActive(false);
    }

    void Start()
    {
        gamePanel.text = "Level " + GameManager.Instance.LevelNumber;
        victoryPanel.text = "Level " + (GameManager.Instance.LevelNumber + 1);
        mainMenuPrev.text = $"{GameManager.Instance.LevelNumber - 1}";
        mainMenuCur.text = $"{GameManager.Instance.LevelNumber}";
        mainMenuNex.text = $"{GameManager.Instance.LevelNumber + 1}";
    }

    // Update is called once per frame
    void Update()
    {

    }

    // Booster tutorial pointer is off for now.
    // // GameManager calls this on the level a power-up unlocks; the pointer stays until a power-up is tapped.
    // // `seenKey` is a PlayerPrefs flag: once the player dismisses the pointer, it never shows for that key again.
    // public void PointAt(RectTransform target, string seenKey)
    // {
    //     if (target == null) return;
    //     if (PlayerPrefs.GetInt(seenKey, 0) == 1) { Debug.Log($"UIManager: pointer skipped, '{seenKey}' already seen (Edit > Clear All PlayerPrefs)."); return; }
    //     if (pendingKey != null) return; // one hand at a time; the next power-up gets it after this one is dismissed
    //     pendingKey = seenKey;
    //     Debug.Log($"UIManager: pointer shown for '{seenKey}'.");
    //     // The target sits on another canvas than the pointer, so compare them in screen pixels, not world units.
    //     var targetCanvas = target.GetComponentInParent<Canvas>().rootCanvas;
    //     var cam = targetCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : targetCanvas.worldCamera;
    //     PlaceAtScreen(RectTransformUtility.WorldToScreenPoint(cam, target.position));
    // }
    //
    // // Puts the pointer over a 3D object (e.g. a pipe) as seen by the main camera.
    // public void PointAtWorld(Vector3 worldPos)
    // {
    //     if (Camera.main == null) return;
    //     PlaceAtScreen(Camera.main.WorldToScreenPoint(worldPos));
    // }
    //
    // void PlaceAtScreen(Vector2 screen)
    // {
    //     if (pointer == null) return;
    //     var canvas = pointer.GetComponentInParent<Canvas>(true).rootCanvas;
    //     canvas.gameObject.SetActive(true); // the pointer's canvas may be saved inactive in the scene
    //     var cam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
    //     if (RectTransformUtility.ScreenPointToWorldPointInRectangle((RectTransform)pointer.parent, screen, cam, out var p))
    //         pointer.position = p;
    //     var lp = pointer.localPosition;
    //     pointer.localPosition = new Vector3(lp.x, lp.y, 0f); // drop any depth left over from reparenting
    //     pointer.gameObject.SetActive(true);
    // }
    //
    // string pendingKey; // intro flag to save when the pointer is dismissed
    //
    // public void HidePointer()
    // {
    //     if (pendingKey != null)
    //     {
    //         PlayerPrefs.SetInt(pendingKey, 1);
    //         pendingKey = null;
    //     }
    //     if (pointer != null) pointer.gameObject.SetActive(false);
    // }

    public void RemoveHeart()
    {
        if (hearts.Count > 0)
        {
            hearts[0].GetComponent<HeartMove>().enabled = true;
            hearts.RemoveAt(0);
        }
    }


}
