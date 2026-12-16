using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public string targetTag = "Player";
    public float maxDistance = 100f;

    public GameObject gameOverUI;

    [SerializeField] private int health = 3;

    public static GameManager Instance;

    // Level shown to the player: 1 for level-1, 2 for level-2, ...
    public int LevelNumber => LevelLoader.CurrentLevel;
    void Start()
    {
        Instance = this;
    }

    public void HealthControl()
    {
        health--;
        if (health <= 0)
        {
            gameOverUI.SetActive(true);
        }

    }

    // Update is called once per frame
    void Update()
    {
        // Pointer covers both mouse (editor) and touch (Android).
        var pointer = Pointer.current;
        if (pointer != null && pointer.press.wasPressedThisFrame)
        {
            Camera cam = Camera.main;


            Ray ray = cam.ScreenPointToRay(pointer.position.ReadValue());
            if (Physics.Raycast(ray, out RaycastHit hit, maxDistance))
            {
                if (hit.collider.CompareTag(targetTag))
                {
                    Pipeline pass = hit.collider.GetComponent<Pipeline>();
                    pass.ChechForward();
                }

            }
        }
    }
}
