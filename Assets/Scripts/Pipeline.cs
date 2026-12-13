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

    private bool isMove;

    private FerryGrid grid;
    private int row, col;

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
    
    public void Init(FerryGrid grid, int r, int c, Direction dir)
    {
        this.grid = grid;
        row = r;
        col = c;
    }

    public void ChechForward()
    {
        if (isMove) return; // already walking off; it no longer occupies the grid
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
        else impulse.GenerateImpulse(); // blocked: shake camera (needs CinemachineImpulseListener on the CinemachineCamera)

    }

   
    
    private void Move()
    {
        if (!isMove) return;
        transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Right"))
        {
            transform.Rotate(0f, 90, 0f, Space.World);
        }
        if (other.CompareTag("Left"))
        {
            transform.Rotate(0f, -90, 0f, Space.World);
        }
        if (other.CompareTag("Destroy"))
        {
            Destroy(this.gameObject);
        }
    }
}
