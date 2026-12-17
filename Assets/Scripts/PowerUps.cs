// Boosters are switched off for now; remove this comment block to bring them back.
/*
using UnityEngine;

// Three boosters, wired to UI buttons in the Inspector:
//   Crane  (SelectCrane)  - next tapped pipe is lifted away even if blocked.
//   Laser  (UseHint)      - a pipe that can leave now glows green and a laser shows its path.
//   Wrench (SelectWrench) - next tapped pipe turns 180°, only if the level stays solvable.
// GameManager hands taps to TryApply first while a booster is armed.
public class PowerUps : MonoBehaviour
{
    public enum Mode { None, Crane, Wrench }

    public static PowerUps Instance { get; private set; }

    public FerryGrid grid;

    [Header("Uses left (shortcut: no shop yet; set per scene)")]
    public int crane = 3;
    public int hint = 5;
    public int wrench = 2;

    [Header("Crane")]
    public Crane craneRig;
    public AudioClip craneSfx;
    public GameObject blackCanvas; // dims the screen behind the tutorial hand

    const string CraneTutorialKey = "CraneTutorialDone"; // 1 once the player has used the crane

    [Header("Laser hint")]
    public Color hintColor = Color.green;
    public float hintDuration = 2f;
    public Material laserMaterial; // an Unlit material; the line takes hintColor
    public float laserWidth = 0.05f;
    public AudioClip hintSfx;

    [Header("Wrench")]
    public AudioClip wrenchSfx;
    public AudioClip refusedSfx; // turning that pipe would lock the level

    public Mode Armed { get; private set; }

    LineRenderer laser;

    void Awake()
    {
        Instance = this;
        laser = gameObject.AddComponent<LineRenderer>();
        laser.positionCount = 2;
        laser.startWidth = laser.endWidth = laserWidth;
        laser.material = laserMaterial;
        laser.startColor = laser.endColor = hintColor;
        laser.enabled = false;
    }

    public void SelectCrane()
    {
        Arm(Mode.Crane, crane);
        // Show which kind of target to tap: the pointer jumps onto a random pipe until one is picked.
        var pipe = Armed == Mode.Crane && grid != null ? grid.RandomOccupant() : null;
        // Aim at the mesh's visual centre; the pipe's origin sits at its base.
        var mesh = pipe != null ? pipe.GetComponentInChildren<Renderer>() : null;
        if (pipe != null && PlayerPrefs.GetInt(CraneTutorialKey, 0) == 0)
        {
            UIManager.Instance.PointAtWorld(mesh != null ? mesh.bounds.center : pipe.transform.position);
            if (blackCanvas != null) blackCanvas.SetActive(true);
        }
        else HideGuide();
    }

    public void SelectWrench()
    {
        Arm(Mode.Wrench, wrench);
        HideGuide();
    }

    void Arm(Mode mode, int usesLeft)
    {
        // Pressing the same button again cancels it.
        Armed = Armed == mode || usesLeft <= 0 ? Mode.None : mode;
    }

    public void UseHint()
    {
        HideGuide();
        if (hint <= 0 || grid == null) return;
        var target = grid.FindClear();
        if (target == null || !target.TryGetComponent(out Pipeline p)) return;
        hint--;
        AudioManager.PlaySfx(hintSfx);
        p.Highlight(hintColor, hintDuration);
        laser.SetPosition(0, p.transform.position);
        laser.SetPosition(1, grid.ExitPoint(p.Row, p.Col));
        laser.enabled = true;
        CancelInvoke(nameof(HideLaser));
        Invoke(nameof(HideLaser), hintDuration);
    }

    // Hides the tutorial hand and the dimming together.
    void HideGuide()
    {
        UIManager.Instance.HidePointer();
        if (blackCanvas != null) blackCanvas.SetActive(false);
    }

    void HideLaser() => laser.enabled = false;

    // Returns true if the tap was used by an armed booster.
    public bool TryApply(Pipeline p)
    {
        switch (Armed)
        {
            case Mode.Crane:
                if (craneRig == null || !craneRig.Pick(p)) return true;
                crane--;
                PlayerPrefs.SetInt(CraneTutorialKey, 1);
                AudioManager.PlaySfx(craneSfx);
                break;
            case Mode.Wrench:
                if (!p.TurnAround())
                {
                    AudioManager.PlaySfx(refusedSfx); // stays armed: pick another pipe
                    return true;
                }
                wrench--;
                AudioManager.PlaySfx(wrenchSfx);
                break;
            default:
                return false;
        }
        Armed = Mode.None;
        HideGuide();
        HideLaser(); // the hinted path may have changed
        return true;
    }
}
*/
