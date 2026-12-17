using System.Collections;
using FerryPuzzle.Levels;
using Unity.Cinemachine;
using UnityEngine;

[RequireComponent(typeof(CinemachineImpulseSource))]
public class Pipeline : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float moveSpeed = 5f;

    public Transform startPoint;

    public float distance = 100f;

    public LayerMask hitLayers;
    private CinemachineImpulseSource impulse;

    public int layerIndex = 7;

    public AudioClip blockedSfx;           // played when the tapped pipe cannot move
    public Color flashColor = Color.red;
    public float flashDuration = 0.2f;
    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    Coroutine flashing;

    private bool isMove;
    private bool lifted; // taken by the crane

    private FerryGrid grid;
    private int row, col;
    public int Row => row;
    public int Col => col;

    public static Pipeline Instance;

    void Awake()
    {
        Instance = this;
    }


    void Start()
    {
        impulse = GetComponent<CinemachineImpulseSource>(); // tuned in the Inspector

    }

    // Update is called once per frame
    void Update()
    {

        Debug.DrawRay(startPoint.position, startPoint.forward * distance, Color.red);
        Move();
    }
    
    public void Init(FerryGrid grid, int r, int c)
    {
        this.grid = grid;
        row = r;
        col = c;
    }

    public void ChechForward()
    {
        if (isMove || lifted) return; // already leaving; it no longer occupies the grid
        if (grid == null)
        {
            Debug.LogWarning("Pipeline was not spawned by LevelLoader; remove hand-placed pipelines from the scene.", this);
            return;
        }
        // Same rule the level generator uses, so a level that validates in the editor plays the same.
        if (grid.IsPathClear(row, col))
        {
            grid.Remove(row, col);
            isMove = true;
            gameObject.layer = layerIndex;
        }
        else
        {
            //impulse.GenerateImpulse(); 
            AudioManager.PlaySfx(blockedSfx);
            GameManager.Instance.HealthControl();
            UIManager.Instance.RemoveHeart();
            Flash();
            // var blocker = grid.FirstBlocker(row, col);
            // if (blocker != null && blocker.TryGetComponent(out Pipeline p)) p.Flash();
        }

    }

   
    
    // Tints every renderer of this pipe once; a property block leaves the shared materials untouched.
    public void Flash()
    {
        if (flashing != null) StopCoroutine(flashing);
        flashing = StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        UIManager.Instance.vignette.SetActive(true);
        // var renderers = GetComponentsInChildren<Renderer>();
        // var block = new MaterialPropertyBlock();
        // block.SetColor(BaseColorId, flashColor);
        // foreach (var r in renderers) r.SetPropertyBlock(block);
         yield return new WaitForSeconds(flashDuration);
       // foreach (var r in renderers) r.SetPropertyBlock(null);
        UIManager.Instance.vignette.SetActive(false);
        flashing = null;
    }

    // Boosters are off for now.
    // // Hint: tints every renderer for a while; a property block leaves the shared materials untouched.
    // public void Highlight(Color color, float duration) => StartCoroutine(HighlightRoutine(color, duration));
    //
    // IEnumerator HighlightRoutine(Color color, float duration)
    // {
    //     var renderers = GetComponentsInChildren<Renderer>();
    //     var block = new MaterialPropertyBlock();
    //     block.SetColor(BaseColorId, color);
    //     foreach (var r in renderers) r.SetPropertyBlock(block);
    //     yield return new WaitForSeconds(duration);
    //     foreach (var r in renderers) if (r) r.SetPropertyBlock(null);
    // }
    //
    // // Crane: leaves the grid at once, whatever is in front; the Crane rig carries it away.
    // public bool TakeFromGrid()
    // {
    //     if (isMove || lifted || grid == null) return false;
    //     lifted = true;
    //     grid.Remove(row, col);
    //     return true;
    // }
    //
    // // Wrench: turns the pipe around, only if that keeps the level solvable.
    // public bool TurnAround()
    // {
    //     if (isMove || lifted || grid == null || !grid.CanFlip(row, col)) return false;
    //     grid.Flip(row, col);
    //     transform.Rotate(0f, 180f, 0f, Space.World);
    //     return true;
    // }

    private void Move()
    {
        if (!isMove) return;
        transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Destroy"))
        {
            Destroy(this.gameObject);
        }
    }
}
