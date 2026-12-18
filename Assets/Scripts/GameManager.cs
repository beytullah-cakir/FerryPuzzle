using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public string targetTag = "Player";
    public float maxDistance = 100f;

    public GameObject gameOverUI;
    public AudioClip tapSfx; // plays whenever a pipe is tapped

    [SerializeField] private int health = 3;

    public static GameManager Instance;

    // Level shown to the player: 1 for level-1, 2 for level-2, ...
    public int LevelNumber => LevelLoader.CurrentLevel;

    // Boosters are off: the list stays serialized so the scene keeps its lock links.
    public List<PowersUp> powersUps = new();
    void Awake()
    {
        Instance = this; // UIManager.Start reads LevelNumber; Start order between scripts is not fixed
    }

    void Start()
    {
        // ChechkPowers();
    }

    // void ChechkPowers()
    // {
    //     for (int i = 0; i < powersUps.Count; i++)
    //     {
    //         var item = powersUps[i];
    //         if (item.unlockLevel > LevelNumber) continue;
    //         // Point the tutorial hand at a power-up the player has not been introduced to yet (the lock sits
    //         // on the button). UIManager remembers it in PlayerPrefs, so it shows until the first use, once.
    //         if (item.destroyObject != null)
    //             UIManager.Instance.PointAt((RectTransform)item.destroyObject.transform, "PowerUpIntro_" + i);
    //         Destroy(item.destroyObject);
    //     }
    // }

    public void HealthControl()
    {
        health--;
        if (health <= 0)
        {
            gameOverUI.SetActive(true);
            CrazyGamesBridge.GameplayStop();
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
                    AudioManager.PlaySfx(tapSfx);
                    Pipeline pass = hit.collider.GetComponent<Pipeline>();
                    // if (PowerUps.Instance == null || !PowerUps.Instance.TryApply(pass)) pass.ChechForward();
                    pass.ChechForward();
                }

            }
        }
    }
}
[Serializable]
public class PowersUp
{
    public GameObject destroyObject;

    public int unlockLevel;

}
