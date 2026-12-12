using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public string targetTag = "Player";
    public float maxDistance = 100f;
    void Start()
    {
        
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
                    Passenger pass = hit.collider.GetComponent<Passenger>();
                    pass.ChechForward();
                }
                
            }
        }
    }
}
